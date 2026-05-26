namespace MyBlog.Shared.Models;

public class UserModel
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    // This will hold the cryptographically salted password string, NEVER plain text!
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property: EF Core uses this to understand the 1-to-Many link
    [System.Text.Json.Serialization.JsonIgnore] 
    public List<BlogPostModel> BlogPosts { get; set; } = new();
}