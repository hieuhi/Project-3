namespace EProject.Application.Queries;

public sealed class QueryDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<QueryResponseDto> Responses { get; set; } = new();
}

public sealed class QueryResponseDto
{
    public int Id { get; set; }
    public string AdminName { get; set; } = string.Empty;
    public string ResponseText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateQueryRequest
{
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class ReplyQueryRequest
{
    public string ResponseText { get; set; } = string.Empty;
}