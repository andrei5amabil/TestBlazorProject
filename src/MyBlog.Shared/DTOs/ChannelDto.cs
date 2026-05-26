namespace MyBlog.Shared.DTOs;

public record ChannelDto(int Id, string Name, string Description);
public record CreateChannelRequest(string Name, string Description);
public record MessageReceiveDto(int Id, int ChannelId, string Content, string SenderUsername, DateTime Timestamp);