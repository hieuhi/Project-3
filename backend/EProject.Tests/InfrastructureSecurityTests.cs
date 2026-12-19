using System.IdentityModel.Tokens.Jwt;
using System.Text;
using EProject.Domain.Entities;
using EProject.Infrastructure.Files;
using EProject.Infrastructure.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Moq;
using SkiaSharp;

namespace EProject.Tests;

public class InfrastructureSecurityTests
{
    [Fact]
    public void HtmlSanitizer_StripsDangerousMarkupAndKeepsSafeTags()
    {
        var sanitizer = new HtmlSanitizerService();
        var dirty = "<p>Hello <strong>world</strong></p><script>alert(1)</script><iframe src=\"https://evil.com\"></iframe><a href=\"javascript:alert(2)\">bad</a><a href=\"https://example.com\">good</a><img src=\"x\" onerror=\"alert(3)\" />";

        var clean = sanitizer.Sanitize(dirty);

        Assert.Contains("<p>Hello <strong>world</strong></p>", clean);
        Assert.Contains("https://example.com", clean);
        Assert.DoesNotContain("<script", clean, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<iframe", clean, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("javascript:", clean, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", clean, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PasswordHasher_HashesAndVerifiesCorrectly()
    {
        var hasher = new PasswordHasherService();
        var hash = hasher.Hash("StrongPass123");

        Assert.NotEqual("StrongPass123", hash);
        Assert.True(hasher.Verify("StrongPass123", hash));
        Assert.False(hasher.Verify("WrongPass123", hash));
    }

    [Fact]
    public void JwtTokenService_CreatesTokenWithExpectedClaimsAndTokenHelpers()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "unit-test-super-secret-signing-key-32+bytes",
                ["Jwt:Issuer"] = "EProject.API",
                ["Jwt:Audience"] = "EProject.Client",
                ["Jwt:ExpiresMinutes"] = "30"
            })
            .Build();

        var service = new JwtTokenService(config);
        var user = new User
        {
            Id = 42,
            Username = "alice",
            Email = "alice@example.com",
            TokenVersion = 3,
            UserRoles = [new UserRole { Role = new Role { Name = "User" } }]
        };

        var jwt = service.CreateToken(user);
        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(jwt);

        Assert.Equal("42", parsed.Subject);
        Assert.Equal("3", parsed.Claims.First(c => c.Type == "tv").Value);
        Assert.Contains(parsed.Claims, c => c.Type == JwtRegisteredClaimNames.Jti && !string.IsNullOrEmpty(c.Value));

        var raw1 = service.GenerateSecureToken();
        var raw2 = service.GenerateSecureToken();
        Assert.NotEqual(raw1, raw2);
        Assert.Equal(service.HashToken(raw1), service.HashToken(raw1));
        Assert.Equal(64, service.HashToken(raw1).Length);
    }

    [Fact]
    public async Task LocalFileUploadService_AcceptsValidPngAndRejectsSpoofedFiles()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "ht-upload-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var env = new Mock<IWebHostEnvironment>();
            env.Setup(e => e.ContentRootPath).Returns(tempDir);
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["FileUpload:MaxSizeMb"] = "5" })
                .Build();

            var service = new LocalFileUploadService(env.Object, config);

            // 1. Valid PNG generated via SkiaSharp
            using var bitmap = new SKBitmap(16, 16);
            bitmap.Erase(SKColors.DarkRed);
            using var img = SKImage.FromBitmap(bitmap);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);
            await using var validStream = new MemoryStream(data.ToArray());

            var ok = await service.SaveAsync(validStream, "test.png", validStream.Length);
            Assert.True(ok.Success);
            Assert.StartsWith("/uploads/", ok.Url);
            Assert.EndsWith(".png", ok.Url);

            // 2. Disallowed extension (.svg)
            await using var svgStream = new MemoryStream(Encoding.UTF8.GetBytes("<svg></svg>"));
            var badExt = await service.SaveAsync(svgStream, "xss.svg", svgStream.Length);
            Assert.False(badExt.Success);

            // 3. Spoofed magic bytes (text renamed .jpg)
            await using var spoofStream = new MemoryStream(Encoding.UTF8.GetBytes("not actually a jpeg"));
            var spoof = await service.SaveAsync(spoofStream, "fake.jpg", spoofStream.Length);
            Assert.False(spoof.Success);

            // 4. Oversized (> 5MB)
            var oversized = await service.SaveAsync(new MemoryStream([0xFF, 0xD8, 0xFF]), "big.jpg", 6L * 1024 * 1024);
            Assert.False(oversized.Success);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }
}
