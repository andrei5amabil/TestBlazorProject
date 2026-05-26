using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyBlog.Api.Data;
using MyBlog.Shared.DTOs;
using MyBlog.Shared.Models;
using MyBlog.Api.Hubs;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Fetch connection string and register PostgreSQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorCors", policy =>
    {
        policy.WithOrigins("http://localhost:5000", "https://localhost:5001") // Adjust to your Blazor launch URLs
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // Required for SignalR
    });
});

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.Request.Path;
            
            // If the incoming request is targeting our hub URL path, intercept the token
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/chathub"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
// Register .NET's built-in password utility
builder.Services.AddScoped<PasswordHasher<UserModel>>();

var app = builder.Build();

app.UseCors("BlazorCors");

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/register", async (RegisterRequest request, AppDbContext db, PasswordHasher<UserModel> hasher) =>
{
    if (await db.Users.AnyAsync(u => u.Email == request.Email))
    {
        return Results.BadRequest(new AuthResponse { IsSuccess = false, ErrorMessage = "Email is already in use." });
    }

    var newUser = new UserModel
    {
        Username = request.Username,
        Email = request.Email
    };
    
    // Scramble the password securely before saving
    newUser.PasswordHash = hasher.HashPassword(newUser, request.Password);

    db.Users.Add(newUser);
    await db.SaveChangesAsync();

    return Results.Ok(new AuthResponse { IsSuccess = true });
});

// Account Login & Token Issuance
app.MapPost("/api/auth/login", async (LoginRequest request, AppDbContext db, PasswordHasher<UserModel> hasher, IConfiguration config) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
    if (user == null)
    {
        return Results.BadRequest(new AuthResponse { IsSuccess = false, ErrorMessage = "Invalid credentials." });
    }

    // Verify incoming plain-text against saved hash
    var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (result == PasswordVerificationResult.Failed)
    {
        return Results.BadRequest(new AuthResponse { IsSuccess = false, ErrorMessage = "Invalid credentials." });
    }

    // Generate cryptographic token containing User Identity claims
    var tokenHandler = new JwtSecurityTokenHandler();
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        Issuer = config["Jwt:Issuer"],
        Audience = config["Jwt:Audience"],
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);

    return Results.Ok(new AuthResponse
    {
        IsSuccess = true,
        Token = tokenHandler.WriteToken(token),
        Username = user.Username
    });
});

app.MapGet("/api/posts", async (AppDbContext db) =>
{
    var posts = await db.BlogPosts.Include(b => b.Author).ToListAsync();
    
    // 2. Safely map the usernames over before converting the data into a JSON response
    foreach (var post in posts)
    {
        post.AuthorName = post.Author?.Username ?? "Anonymous";
    }

    return Results.Ok(posts);
});

// .RequireAuthorization() locks this down. Anonymous requests will get an automatic HTTP 401 Unauthorized response.
app.MapPost("/api/posts", async (BlogPostModel newPost, AppDbContext db, ClaimsPrincipal user) =>
{
    // Extract the logged-in User ID straight out of the secure incoming JWT token claims
    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
    if (userIdClaim == null) return Results.Unauthorized();

    newPost.UserId = int.Parse(userIdClaim.Value);
    newPost.CreatedAt = DateTime.UtcNow;

    newPost.AuthorName = user.FindFirst(ClaimTypes.Name)?.Value ?? "Anonymous";

    db.BlogPosts.Add(newPost);
    await db.SaveChangesAsync();

    return Results.Created($"/api/posts/{newPost.Id}", newPost);
}).RequireAuthorization();


// REST Endpoints for layout bootstrapping
app.MapGet("/api/channels", async (AppDbContext db) => 
    Results.Ok(await db.Channels.Select(c => new ChannelDto(c.Id, c.Name, c.Description)).ToListAsync()));

app.MapGet("/api/channels/{channelId:int}/messages", async (int channelId, AppDbContext db) =>
{
    var messages = await db.ChannelMessages
        .Where(m => m.ChannelId == channelId)
        .Include(m => m.Sender)
        .OrderBy(m => m.Timestamp)
        .Take(50) // Read baseline back-history limit
        .ToListAsync();

    var payload = messages.Select(m => new MessageReceiveDto(
        m.Id, m.ChannelId, m.Content, m.Sender?.Username ?? "Anonymous", m.Timestamp));

    return Results.Ok(payload);
});

app.MapHub<ChatHub>("/chathub");

app.Run();