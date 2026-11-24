namespace EProject.Application.Members;
public sealed class MemberDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Occupation { get; set; }
}