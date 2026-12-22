using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public interface IRentalService
{
    Task<List<Rental>> GetByCustomerAsync(string customerId);
    Task<List<Rental>> GetByOwnerAsync(string ownerId);
    Task<List<Rental>> GetAllAsync();
    Task<Rental?> GetByIdAsync(string id);
    Task CreateAsync(Rental rental);
    Task UpdateStatusAsync(string id, string status);
    Task<bool> IsProductAvailableAsync(string productId, DateTime start, DateTime end);
    Task<List<Rental>> GetActiveRentalsForProductAsync(string productId);
}