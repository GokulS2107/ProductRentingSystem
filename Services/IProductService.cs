using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<List<Product>> GetApprovedAsync();
    Task<Product?> GetByIdAsync(string id);
    Task<List<Product>> GetByOwnerAsync(string ownerId);
    Task<List<Product>> GetByCategoryAsync(string categoryId);
    Task<List<Product>> SearchAsync(string? keyword, string? categoryId, decimal? minPrice, decimal? maxPrice);
    Task CreateAsync(Product product);
    Task UpdateAsync(string id, Product product);
    Task DeleteAsync(string id);
    Task ApproveAsync(string id);
    Task<List<Category>> GetCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(string id);
    Task CreateCategoryAsync(Category category);
    Task UpdateCategoryAsync(string id, Category category);
    Task DeleteCategoryAsync(string id);
}