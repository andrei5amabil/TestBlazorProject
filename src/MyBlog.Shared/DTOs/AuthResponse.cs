namespace MyBlog.Shared.DTOs;

public class AuthResponse
{
    // Tells the frontend if the operation succeeded
    public bool IsSuccess { get; set; }

    // If successful, the server passes back the signed secure JSON Web Token (JWT)
    public string Token { get; set; } = string.Empty;

    // If failed, the server passes back a clean message to show the user (e.g., "Email already in use")
    public string ErrorMessage { get; set; } = string.Empty;

    // Convenient for displaying "Welcome, Andrei!" in the UI layout header
    public string Username { get; set; } = string.Empty;
}