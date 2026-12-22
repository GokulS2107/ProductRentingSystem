using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public interface IPaymentService
{
    Task<Payment> CreateAsync(Payment payment);
    Task<Payment?> GetByIdAsync(string id);
    Task<List<Payment>> GetAllAsync();
    Task<List<Payment>> GetByOwnerAsync(string ownerId);
    Task<List<Payment>> GetByCustomerAsync(string customerId);
    Task UpdateStatusAsync(string id, string status);
    Task<decimal> GetOwnerEarningsAsync(string ownerId);
}