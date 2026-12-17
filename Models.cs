using System.ComponentModel.DataAnnotations;

namespace NotesApi;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class Note
{
    public int Id { get; set; }
    public string Content { get; set; } = "";
    public int UserId { get; set; }
    public User? User { get; set; }
}

public class CredentialsRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(1)] public string Password { get; set; } = "";
}

public class NoteRequest
{
    [Required] public string Content { get; set; } = "";
}

public record NoteResponse(int Id, string Content);
