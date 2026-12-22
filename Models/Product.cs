using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProductRentingSystem.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;

    public decimal PricePerDay { get; set; }
    public decimal? PricePerWeek { get; set; }
    public decimal? PricePerMonth { get; set; }
    public decimal SecurityDeposit { get; set; }

    public string ImageUrl { get; set; } = "/images/banner.jpg";
    public List<string> Images { get; set; } = new();

    public bool IsAvailable { get; set; } = true;
    public bool IsApproved { get; set; } = false;
    public int StockQuantity { get; set; } = 1;

    public double AverageRating { get; set; } = 0;
    public int ReviewCount { get; set; } = 0;
    public int ViewCount { get; set; } = 0;

    public string Location { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}