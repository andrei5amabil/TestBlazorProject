namespace MyBlog.Shared.Models;

public class ChannelModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "general", "tech-talk"
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property for EF Core
    public ICollection<ChannelMessageModel> Messages { get; set; } = new List<ChannelMessageModel>();
}