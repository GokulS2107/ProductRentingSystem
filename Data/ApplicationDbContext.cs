using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Data;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
}

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<ApplicationUser> Users => _database.GetCollection<ApplicationUser>("Users");
    public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("Categories");
    public IMongoCollection<Rental> Rentals => _database.GetCollection<Rental>("Rentals");
    public IMongoCollection<Payment> Payments => _database.GetCollection<Payment>("Payments");
    public IMongoCollection<Review> Reviews => _database.GetCollection<Review>("Reviews");
    public IMongoCollection<Wishlist> Wishlists => _database.GetCollection<Wishlist>("Wishlists");
    public IMongoCollection<Notification> Notifications => _database.GetCollection<Notification>("Notifications");
    public IMongoCollection<PasswordResetToken> PasswordResetTokens =>
    _database.GetCollection<PasswordResetToken>("PasswordResetTokens");
}