using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public class RentalService : IRentalService
{
    private readonly MongoDbContext _db;

    public RentalService(MongoDbContext db) => _db = db;

    public async Task<List<Rental>> GetByCustomerAsync(string customerId) =>
        await _db.Rentals.Find(r => r.CustomerId == customerId).SortByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<List<Rental>> GetByOwnerAsync(string ownerId) =>
        await _db.Rentals.Find(r => r.OwnerId == ownerId).SortByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<List<Rental>> GetAllAsync() =>
        await _db.Rentals.Find(_ => true).SortByDescending(r => r.CreatedAt).ToListAsync();

    public async Task<Rental?> GetByIdAsync(string id) =>
        await _db.Rentals.Find(r => r.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Rental rental)
    {
        rental.CreatedAt = DateTime.UtcNow;
        await _db.Rentals.InsertOneAsync(rental);
    }

    public async Task UpdateStatusAsync(string id, string status)
    {
        var update = Builders<Rental>.Update.Set(r => r.Status, status);
        if (status == "Approved") update = update.Set(r => r.ApprovedAt, DateTime.UtcNow);
        if (status == "Completed") update = update.Set(r => r.CompletedAt, DateTime.UtcNow);
        await _db.Rentals.UpdateOneAsync(r => r.Id == id, update);
    }

    public async Task<bool> IsProductAvailableAsync(string productId, DateTime start, DateTime end)
    {
        var activeStatuses = new[] { "Approved", "Active" };
        var conflicting = await _db.Rentals.Find(r =>
            r.ProductId == productId &&
            activeStatuses.Contains(r.Status) &&
            r.StartDate <= end && r.EndDate >= start).CountDocumentsAsync();
        return conflicting == 0;
    }

    public async Task<List<Rental>> GetActiveRentalsForProductAsync(string productId)
    {
        var activeStatuses = new[] { "Approved", "Active" };
        return await _db.Rentals.Find(r => r.ProductId == productId && activeStatuses.Contains(r.Status)).ToListAsync();
    }
}