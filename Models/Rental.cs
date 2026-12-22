using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProductRentingSystem.Models;

public class Rental
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string ProductId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }

    public decimal DailyRate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal TotalAmount { get; set; }

    // Pending, Approved, Rejected, Active, Completed, Cancelled
    public string Status { get; set; } = "Pending";

    public string? DeliveryAddress { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ApprovedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}