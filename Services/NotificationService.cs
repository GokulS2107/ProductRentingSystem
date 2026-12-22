using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public interface INotificationService
{
    Task CreateAsync(string userId, string title, string message, string type = "Info", string? link = null);
    Task<List<Notification>> GetForUserAsync(string userId);
    Task MarkAsReadAsync(string id);
    Task<int> GetUnreadCountAsync(string userId);
}

public class NotificationService : INotificationService
{
    private readonly MongoDbContext _db;

    public NotificationService(MongoDbContext db) => _db = db;

    public async Task CreateAsync(string userId, string title, string message, string type = "Info", string? link = null)
    {
        await _db.Notifications.InsertOneAsync(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            Link = link,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<List<Notification>> GetForUserAsync(string userId) =>
        await _db.Notifications
            .Find(n => n.UserId == userId)
            .SortByDescending(n => n.CreatedAt)
            .Limit(20)
            .ToListAsync();

    public async Task MarkAsReadAsync(string id)
    {
        var update = Builders<Notification>.Update.Set(n => n.IsRead, true);
        await _db.Notifications.UpdateOneAsync(n => n.Id == id, update);
    }

    public async Task<int> GetUnreadCountAsync(string userId) =>
        (int)await _db.Notifications.CountDocumentsAsync(n => n.UserId == userId && !n.IsRead);
}