using Microsoft.EntityFrameworkCore;
using MyBlog.Shared.Models; 

namespace MyBlog.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<BlogPostModel> BlogPosts => Set<BlogPostModel>();

    public DbSet<UserModel> Users => Set<UserModel>();

    public DbSet<ChannelModel> Channels => Set<ChannelModel>();
public DbSet<ChannelMessageModel> ChannelMessages => Set<ChannelMessageModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Instructs EF Core to treat this strictly as an in-memory runtime property
        modelBuilder.Entity<BlogPostModel>().Ignore(b => b.AuthorName);
        modelBuilder.Entity<ChannelMessageModel>().Ignore(c => c.SenderUsername);

        modelBuilder.Entity<ChannelModel>().HasData(
        new ChannelModel 
        { 
            Id = 1, 
            Name = "general", 
            Description = "Company-wide chat and announcements",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        },
        new ChannelModel 
        { 
            Id = 2, 
            Name = "gaming", 
            Description = "Post your setups and gaming clips",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        }
    );
    }
}