namespace MyBlog.Shared.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class BlogPostModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int UserId { get; set; }

    public string AuthorName { get; set; } = string.Empty;

    // 2. Navigation property to easily fetch author details in C#
    [ForeignKey("UserId")]
    [System.Text.Json.Serialization.JsonIgnore]
    public UserModel? Author { get; set; }
}