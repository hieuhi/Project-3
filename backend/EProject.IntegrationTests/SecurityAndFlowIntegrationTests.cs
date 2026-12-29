using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EProject.IntegrationTests;

public class SecurityAndFlowIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SecurityAndFlowIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClientWithIp(string ip, bool handleCookies = false)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = handleCookies,
            AllowAutoRedirect = false
        });
        client.DefaultRequestHeaders.Add("X-Forwarded-For", ip);
        return client;
    }

    private static async Task<(string? Token, string? RefreshToken)> LoginAsync(HttpClient client, string username, string password, bool isMobile = false)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/Auth/login")
        {
            Content = JsonContent.Create(new { username, password })
        };
        req.Headers.Add("X-Requested-With", "HeritageTrail");
        if (isMobile) req.Headers.Add("X-Client-Type", "mobile");

        var res = await client.SendAsync(req);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.TryGetProperty("token", out var tk) ? tk.GetString() : null;
        var refresh = json.TryGetProperty("refreshToken", out var rt) ? rt.GetString() : null;
        return (token, refresh);
    }

    [Fact]
    public async Task SecurityHeaders_ArePresentOnApiResponses()
    {
        var client = CreateClientWithIp("10.0.0.1");
        var res = await client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("nosniff", res.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", res.Headers.GetValues("X-Frame-Options").Single());
        Assert.Contains("default-src 'none'", res.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Fact]
    public async Task AuthLifecycle_WebHidesTokenAndLogoutRevokesJwtImmediately()
    {
        // Web login sets HttpOnly cookies and does NOT leak raw JWT in JSON
        var webClient = CreateClientWithIp("10.0.0.2", handleCookies: true);
        var (webToken, webRefresh) = await LoginAsync(webClient, "alice", "Alice@12345", isMobile: false);
        Assert.Null(webToken);
        Assert.Null(webRefresh);

        // Mobile login returns Bearer token and refreshToken
        var mobileClient = CreateClientWithIp("10.0.0.3");
        var (mobileToken, mobileRefresh) = await LoginAsync(mobileClient, "alice", "Alice@12345", isMobile: true);
        Assert.False(string.IsNullOrEmpty(mobileToken));
        Assert.False(string.IsNullOrEmpty(mobileRefresh));

        // /me succeeds with cookie
        var meRes = await webClient.GetAsync("/api/Auth/me");
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);

        // Logout with CSRF header revokes token version immediately
        using var logoutReq = new HttpRequestMessage(HttpMethod.Post, "/api/Auth/logout");
        logoutReq.Headers.Add("X-Requested-With", "HeritageTrail");
        var logoutRes = await webClient.SendAsync(logoutReq);
        Assert.Equal(HttpStatusCode.OK, logoutRes.StatusCode);

        // Old Bearer JWT is now immediately rejected
        mobileClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", mobileToken);
        var revokedRes = await mobileClient.GetAsync("/api/Auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, revokedRes.StatusCode);
    }

    [Fact]
    public async Task CsrfProtection_BlocksCookieMutationWithoutHeader()
    {
        var client = CreateClientWithIp("10.0.0.4", handleCookies: true);
        await LoginAsync(client, "alice", "Alice@12345", isMobile: false);

        var res = await client.PostAsJsonAsync("/api/queries", new
        {
            subject = "Heritage Site Information",
            message = "What time does the temple open on Sunday?"
        });

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    [Fact]
    public async Task Rbac_EnforcesAdminOnlyAndAuthenticatedEndpoints()
    {
        var anon = CreateClientWithIp("10.0.0.5");
        Assert.Equal(HttpStatusCode.Unauthorized, (await anon.GetAsync("/api/Auth/me")).StatusCode);

        var (aliceToken, _) = await LoginAsync(anon, "alice", "Alice@12345", isMobile: true);
        anon.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aliceToken);

        Assert.Equal(HttpStatusCode.Forbidden, (await anon.GetAsync("/api/Admin/audit-logs")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await anon.GetAsync("/api/members")).StatusCode);
    }

    [Fact]
    public async Task QueriesAndEvents_EnforceEmailVerificationTopicWhitelistAndDuplicateCheck()
    {
        // Unverified user bob is blocked
        var bobClient = CreateClientWithIp("10.0.0.6");
        var (bobToken, _) = await LoginAsync(bobClient, "bob", "Bob@12345", isMobile: true);
        bobClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bobToken);

        var bobQuery = await bobClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Heritage Site Information",
            message = "Can I visit the temple this weekend?"
        });
        Assert.Equal(HttpStatusCode.BadRequest, bobQuery.StatusCode);

        var bobEvent = await bobClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678"
        });
        Assert.Equal(HttpStatusCode.BadRequest, bobEvent.StatusCode);

        var bobInvite = await bobClient.PostAsJsonAsync("/api/email-invitations", new
        {
            heritageSiteId = 1,
            recipientEmail = "friend@example.com"
        });
        Assert.Equal(HttpStatusCode.BadRequest, bobInvite.StatusCode);

        // Verified user alice: invalid topic & link spam rejected, valid succeeds
        var aliceClient = CreateClientWithIp("10.0.0.7");
        var (aliceToken, _) = await LoginAsync(aliceClient, "alice", "Alice@12345", isMobile: true);
        aliceClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aliceToken);

        var badTopic = await aliceClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Buy Cheap Watch",
            message = "Check out my special offer today!"
        });
        Assert.Equal(HttpStatusCode.BadRequest, badTopic.StatusCode);

        var linkSpam = await aliceClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Heritage Site Information",
            message = "Please click https://evil.example for info"
        });
        Assert.Equal(HttpStatusCode.BadRequest, linkSpam.StatusCode);

        var okQuery = await aliceClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Heritage Site Information",
            message = "What are the opening hours on weekends?"
        });
        Assert.Equal(HttpStatusCode.OK, okQuery.StatusCode);

        // Valid event registration then duplicate blocked
        var okEvent = await aliceClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678",
            message = "Looking forward to joining!"
        });
        Assert.Equal(HttpStatusCode.OK, okEvent.StatusCode);

        var dupEvent = await aliceClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678"
        });
        Assert.Equal(HttpStatusCode.BadRequest, dupEvent.StatusCode);
    }

    [Fact]
    public async Task AdminAuditLog_AndMemberLock_WorkEndToEnd()
    {
        var adminClient = CreateClientWithIp("10.0.0.8");
        var (adminToken, _) = await LoginAsync(adminClient, "admin", "Admin@123456", isMobile: true);
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var createCat = await adminClient.PostAsJsonAsync("/api/categories", new
        {
            name = "Museums",
            slug = "museums",
            description = "National museums"
        });
        Assert.Equal(HttpStatusCode.Created, createCat.StatusCode);

        var logs = await adminClient.GetFromJsonAsync<JsonElement>("/api/Admin/audit-logs?take=10");
        Assert.True(logs.GetArrayLength() >= 1);

        // Lock charlie and verify his JWT is immediately rejected
        var charlieClient = CreateClientWithIp("10.0.0.9");
        var (charlieToken, _) = await LoginAsync(charlieClient, "charlie", "Charlie@123", isMobile: true);
        charlieClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", charlieToken);

        var members = await adminClient.GetFromJsonAsync<JsonElement>("/api/members");
        var charlieId = members.EnumerateArray().First(m => m.GetProperty("username").GetString() == "charlie").GetProperty("id").GetInt32();

        var lockRes = await adminClient.PutAsJsonAsync($"/api/members/{charlieId}/status", new { isActive = false });
        Assert.Equal(HttpStatusCode.OK, lockRes.StatusCode);

        var charlieAfterLock = await charlieClient.GetAsync("/api/Auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, charlieAfterLock.StatusCode);
    }

    [Fact]
    public async Task RateLimit_AuthEndpointReturns429AfterBurst()
    {
        var client = CreateClientWithIp("10.0.0.99");
        HttpStatusCode? lastStatus = null;
        for (int i = 0; i < 12; i++)
        {
            var res = await client.PostAsJsonAsync("/api/Auth/login", new { username = "nobody", password = "wrong" });
            lastStatus = res.StatusCode;
            if (lastStatus == HttpStatusCode.TooManyRequests) break;
        }
        Assert.Equal(HttpStatusCode.TooManyRequests, lastStatus);
    }

    [Fact]
    public async Task ConcurrentEventRegistration_RespectsMaxParticipantsUnderLoad()
    {
        var lookupClient = CreateClientWithIp("10.0.1.1");
        var programmes = await lookupClient.GetFromJsonAsync<JsonElement>("/api/programmes");
        var limitedId = programmes.EnumerateArray()
            .First(p => p.GetProperty("slug").GetString() == "limited-workshop")
            .GetProperty("id")
            .GetInt32();

        var clients = new List<HttpClient>();
        for (int i = 1; i <= 8; i++)
        {
            var c = CreateClientWithIp($"10.0.1.{10 + i}");
            var (token, _) = await LoginAsync(c, $"race{i}", "Race@12345", isMobile: true);
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            clients.Add(c);
        }

        var tasks = clients.Select(c =>
            c.PostAsJsonAsync("/api/programme-interests", new
            {
                programmeId = limitedId,
                phoneNumber = "0912345678",
                message = "Concurrent test registration"
            }));

        var responses = await Task.WhenAll(tasks);
        var okCount = responses.Count(r => r.StatusCode == HttpStatusCode.OK);
        var badCount = responses.Count(r => r.StatusCode == HttpStatusCode.BadRequest);
        var serverErrCount = responses.Count(r => (int)r.StatusCode >= 500);

        Assert.Equal(0, serverErrCount);
        Assert.Equal(3, okCount);
        Assert.Equal(5, badCount);
    }

    [Fact]
    public async Task RelationalConstraints_EnforceUniqueConstraintsCleanly()
    {
        var adminClient = CreateClientWithIp("10.0.2.1");
        var (adminToken, _) = await LoginAsync(adminClient, "admin", "Admin@123456", isMobile: true);
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var dupCategory = await adminClient.PostAsJsonAsync("/api/categories", new
        {
            name = "Duplicate Temples",
            slug = "temples",
            description = "Should fail unique slug constraint"
        });
        Assert.Equal(HttpStatusCode.BadRequest, dupCategory.StatusCode);

        // Ensure SQLite unique index on (ProgrammeId, UserId) blocks duplicate cleanly (not 500)
        var userClient = CreateClientWithIp("10.0.2.2");
        var (userToken, _) = await LoginAsync(userClient, "constraintuser", "Constraint@123", isMobile: true);
        userClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var first = await userClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678"
        });
        var second = await userClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678"
        });
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task PendingQueryCount_RequiresAdminAndUpdatesOnCreateAndReply()
    {
        // Normal user cannot access pending-count
        var userClient = CreateClientWithIp("10.0.3.1");
        var (userToken, _) = await LoginAsync(userClient, "race1", "Race@12345", isMobile: true);
        userClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var forbiddenRes = await userClient.GetAsync("/api/queries/pending-count");
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRes.StatusCode);

        // Admin reads initial pending count
        var adminClient = CreateClientWithIp("10.0.3.2");
        var (adminToken, _) = await LoginAsync(adminClient, "admin", "Admin@123456", isMobile: true);
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var initialJson = await adminClient.GetFromJsonAsync<JsonElement>("/api/queries/pending-count");
        var initialCount = initialJson.GetProperty("count").GetInt32();

        // Verified user submits a new query
        var createRes = await userClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Visiting & Accessibility",
            message = "Are wheelchair ramps available at the east entrance?"
        });
        Assert.Equal(HttpStatusCode.OK, createRes.StatusCode);
        var createdJson = await createRes.Content.ReadFromJsonAsync<JsonElement>();
        var queryId = createdJson.GetProperty("id").GetInt32();

        // Pending count increases by 1
        var afterCreateJson = await adminClient.GetFromJsonAsync<JsonElement>("/api/queries/pending-count");
        Assert.Equal(initialCount + 1, afterCreateJson.GetProperty("count").GetInt32());

        // Admin replies -> pending count decreases back to initialCount
        var replyRes = await adminClient.PostAsJsonAsync($"/api/queries/{queryId}/reply", new
        {
            responseText = "Yes, wheelchair ramps are available at both gates."
        });
        Assert.Equal(HttpStatusCode.OK, replyRes.StatusCode);

        var afterReplyJson = await adminClient.GetFromJsonAsync<JsonElement>("/api/queries/pending-count");
        Assert.Equal(initialCount, afterReplyJson.GetProperty("count").GetInt32());
    }

    [Fact]
    public async Task UserNotifications_CreatedOnEventRegistrationAndQueryReply_AndMarkReadWorks()
    {
        var userClient = CreateClientWithIp("10.0.4.1");
        var (userToken, _) = await LoginAsync(userClient, "race2", "Race@12345", isMobile: true);
        userClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

        var otherClient = CreateClientWithIp("10.0.4.2");
        var (otherToken, _) = await LoginAsync(otherClient, "race3", "Race@12345", isMobile: true);
        otherClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);

        var adminClient = CreateClientWithIp("10.0.4.3");
        var (adminToken, _) = await LoginAsync(adminClient, "admin", "Admin@123456", isMobile: true);
        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var before = await userClient.GetFromJsonAsync<JsonElement>("/api/notifications/unread-count");
        var initialUnread = before.GetProperty("count").GetInt32();

        // 1. Register for event -> creates EventRegistration notification
        var regRes = await userClient.PostAsJsonAsync("/api/programme-interests", new
        {
            programmeId = 1,
            phoneNumber = "0912345678",
            message = "Notification test registration"
        });
        Assert.Equal(HttpStatusCode.OK, regRes.StatusCode);

        // 2. Submit query -> Admin replies -> creates QueryReply notification
        var qRes = await userClient.PostAsJsonAsync("/api/queries", new
        {
            subject = "Heritage Site Information",
            message = "Do guided tours run every Saturday morning?"
        });
        Assert.Equal(HttpStatusCode.OK, qRes.StatusCode);
        var qId = (await qRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var replyRes = await adminClient.PostAsJsonAsync($"/api/queries/{qId}/reply", new
        {
            responseText = "Yes, guided tours start at 9 AM every Saturday."
        });
        Assert.Equal(HttpStatusCode.OK, replyRes.StatusCode);

        // Verify unread count increased by 2 and both types exist
        var myNotifs = await userClient.GetFromJsonAsync<JsonElement>("/api/notifications/my");
        Assert.Equal(initialUnread + 2, myNotifs.GetProperty("unreadCount").GetInt32());

        var items = myNotifs.GetProperty("items").EnumerateArray().ToList();
        Assert.Contains(items, i => i.GetProperty("type").GetString() == "EventRegistration");
        Assert.Contains(items, i => i.GetProperty("type").GetString() == "QueryReply");

        var firstNotifId = items[0].GetProperty("id").GetInt32();

        // Other user cannot mark another user's notification read (404)
        var otherMark = await otherClient.PutAsync($"/api/notifications/{firstNotifId}/read", null);
        Assert.Equal(HttpStatusCode.NotFound, otherMark.StatusCode);

        // Owner marks 1 read -> unread decreases by 1
        var markOne = await userClient.PutAsync($"/api/notifications/{firstNotifId}/read", null);
        Assert.Equal(HttpStatusCode.OK, markOne.StatusCode);

        var afterOne = await userClient.GetFromJsonAsync<JsonElement>("/api/notifications/unread-count");
        Assert.Equal(initialUnread + 1, afterOne.GetProperty("count").GetInt32());

        // Owner marks all read -> unread becomes 0
        var markAll = await userClient.PutAsync("/api/notifications/read-all", null);
        Assert.Equal(HttpStatusCode.OK, markAll.StatusCode);

        var afterAll = await userClient.GetFromJsonAsync<JsonElement>("/api/notifications/unread-count");
        Assert.Equal(0, afterAll.GetProperty("count").GetInt32());
    }
}
