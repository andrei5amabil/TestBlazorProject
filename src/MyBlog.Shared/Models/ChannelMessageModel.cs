using System.ComponentModel.DataAnnotations.Schema;

namespace MyBlog.Shared.Models;

public class ChannelMessageModel
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Relational Hooks
    public int ChannelId { get; set; }
    public int UserId { get; set; }

    // Runtime-only layout property for frontend rendering
    public string SenderUsername { get; set; } = string.Empty;

    [ForeignKey("ChannelId")]
    public ChannelModel? Channel { get; set; }

    [ForeignKey("UserId")]
    public UserModel? Sender { get; set; }
}