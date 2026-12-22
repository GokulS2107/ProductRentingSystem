using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ProductRentingSystem.Models;

public class ApplicationUser
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    // Role: Customer, Owner, Admin
    public string Role { get; set; } = "Customer";

    public bool IsActive { get; set; } = true;
    public bool IsApproved { get; set; } = true; // Owners need approval
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? ProfileImage { get; set; }
    public Address? Address { get; set; }
}