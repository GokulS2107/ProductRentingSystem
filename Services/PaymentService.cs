using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public class PaymentService : IPaymentService
{
    private readonly MongoDbContext _db;

    public PaymentService(MongoDbContext db) => _db = db;

    public async Task<Payment> CreateAsync(Payment payment)
    {
        payment.CreatedAt = DateTime.UtcNow;
        await _db.Payments.InsertOneAsync(payment);
        return payment;
    }

    public async Task<Payment?> GetByIdAsync(string id) =>
        await _db.Payments.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task<List<Payment>> GetAllAsync() =>
        await _db.Payments.Find(_ => true).SortByDescending(p => p.CreatedAt).ToListAsync();

    public async Task<List<Payment>> GetByOwnerAsync(string ownerId) =>
        await _db.Payments.Find(p => p.OwnerId == ownerId).SortByDescending(p => p.CreatedAt).ToListAsync();

    public async Task<List<Payment>> GetByCustomerAsync(string customerId) =>
        await _db.Payments.Find(p => p.CustomerId == customerId).SortByDescending(p => p.CreatedAt).ToListAsync();

    public async Task UpdateStatusAsync(string id, string status)
    {
        var update = Builders<Payment>.Update.Set(p => p.Status, status);
        if (status == "Completed") update = update.Set(p => p.PaidAt, DateTime.UtcNow);
        await _db.Payments.UpdateOneAsync(p => p.Id == id, update);
    }

    public async Task<decimal> GetOwnerEarningsAsync(string ownerId)
    {
        var payments = await _db.Payments.Find(p => p.OwnerId == ownerId && p.Status == "Completed").ToListAsync();
        return payments.Sum(p => p.Amount);
    }
}