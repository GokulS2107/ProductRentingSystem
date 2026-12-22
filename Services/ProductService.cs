using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public class ProductService : IProductService
{
    private readonly MongoDbContext _db;

    public ProductService(MongoDbContext db) => _db = db;

    public async Task<List<Product>> GetAllAsync() =>
        await _db.Products.Find(_ => true).SortByDescending(p => p.CreatedAt).ToListAsync();

    public async Task<List<Product>> GetApprovedAsync() =>
        await _db.Products.Find(p => p.IsApproved && p.IsAvailable).SortByDescending(p => p.CreatedAt).ToListAsync();

    public async Task<Product?> GetByIdAsync(string id) =>
        await _db.Products.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task<List<Product>> GetByOwnerAsync(string ownerId) =>
        await _db.Products.Find(p => p.OwnerId == ownerId).ToListAsync();

    public async Task<List<Product>> GetByCategoryAsync(string categoryId) =>
        await _db.Products.Find(p => p.CategoryId == categoryId && p.IsApproved).ToListAsync();

    public async Task<List<Product>> SearchAsync(string? keyword, string? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var builder = Builders<Product>.Filter;
        var filters = new List<FilterDefinition<Product>> { builder.Eq(p => p.IsApproved, true) };

        if (!string.IsNullOrWhiteSpace(keyword))
            filters.Add(builder.Or(
                builder.Regex(p => p.Title, new MongoDB.Bson.BsonRegularExpression(keyword, "i")),
                builder.Regex(p => p.Description, new MongoDB.Bson.BsonRegularExpression(keyword, "i"))));

        if (!string.IsNullOrWhiteSpace(categoryId))
            filters.Add(builder.Eq(p => p.CategoryId, categoryId));

        if (minPrice.HasValue)
            filters.Add(builder.Gte(p => p.PricePerDay, minPrice.Value));

        if (maxPrice.HasValue)
            filters.Add(builder.Lte(p => p.PricePerDay, maxPrice.Value));

        return await _db.Products.Find(builder.And(filters)).ToListAsync();
    }

    public async Task CreateAsync(Product product)
    {
        product.CreatedAt = DateTime.UtcNow;
        await _db.Products.InsertOneAsync(product);
    }

    public async Task UpdateAsync(string id, Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        await _db.Products.ReplaceOneAsync(p => p.Id == id, product);
    }

    public async Task DeleteAsync(string id) =>
        await _db.Products.DeleteOneAsync(p => p.Id == id);

    public async Task ApproveAsync(string id)
    {
        var update = Builders<Product>.Update.Set(p => p.IsApproved, true);
        await _db.Products.UpdateOneAsync(p => p.Id == id, update);
    }

    public async Task<List<Category>> GetCategoriesAsync() =>
        await _db.Categories.Find(_ => true).ToListAsync();

    public async Task<Category?> GetCategoryByIdAsync(string id) =>
        await _db.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task CreateCategoryAsync(Category category) =>
        await _db.Categories.InsertOneAsync(category);

    public async Task UpdateCategoryAsync(string id, Category category) =>
        await _db.Categories.ReplaceOneAsync(c => c.Id == id, category);

    public async Task DeleteCategoryAsync(string id) =>
        await _db.Categories.DeleteOneAsync(c => c.Id == id);
}