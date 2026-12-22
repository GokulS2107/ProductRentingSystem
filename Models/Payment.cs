using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProductRentingSystem.Models;

public class Payment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string RentalId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public string Method { get; set; } = "Card"; // Card, Cash, UPI, PayPal
    public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded
    public string TransactionId { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpper();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}