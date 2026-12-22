using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.Services;

public interface IUserService
{
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<ApplicationUser> CreateAsync(ApplicationUser user);
    Task UpdateAsync(string id, ApplicationUser user);
    Task<List<ApplicationUser>> GetAllAsync();
    Task<List<ApplicationUser>> GetByRoleAsync(string role);
    Task ApproveOwnerAsync(string id);
    Task ToggleActiveAsync(string id);

    // Forgot / reset password
    Task<PasswordResetToken> CreatePasswordResetTokenAsync(string email);
    Task<PasswordResetToken?> GetValidResetTokenAsync(string email, string token);
    Task MarkResetTokenUsedAsync(string tokenId);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
}

public class UserService : IUserService
{
    private readonly MongoDbContext _db;

    public UserService(MongoDbContext db) => _db = db;

    public async Task<ApplicationUser?> GetByEmailAsync(string email) =>
        await _db.Users.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<ApplicationUser?> GetByIdAsync(string id) =>
        await _db.Users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<ApplicationUser> CreateAsync(ApplicationUser user)
    {
        user.CreatedAt = DateTime.UtcNow;
        await _db.Users.InsertOneAsync(user);
        return user;
    }

    public async Task UpdateAsync(string id, ApplicationUser user) =>
        await _db.Users.ReplaceOneAsync(u => u.Id == id, user);

    public async Task<List<ApplicationUser>> GetAllAsync() =>
        await _db.Users.Find(_ => true).ToListAsync();

    public async Task<List<ApplicationUser>> GetByRoleAsync(string role) =>
        await _db.Users.Find(u => u.Role == role).ToListAsync();

    public async Task ApproveOwnerAsync(string id)
    {
        var update = Builders<ApplicationUser>.Update.Set(u => u.IsApproved, true);
        await _db.Users.UpdateOneAsync(u => u.Id == id, update);
    }

    public async Task ToggleActiveAsync(string id)
    {
        var user = await GetByIdAsync(id);
        if (user != null)
        {
            var update = Builders<ApplicationUser>.Update.Set(u => u.IsActive, !user.IsActive);
            await _db.Users.UpdateOneAsync(u => u.Id == id, update);
        }
    }

    // ---------- Forgot / reset password ----------

    public async Task<PasswordResetToken> CreatePasswordResetTokenAsync(string email)
    {
        var user = await GetByEmailAsync(email);
        if (user == null) return null!;

        var token = new PasswordResetToken
        {
            UserId = user.Id,
            Email = user.Email,
            Token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        await _db.PasswordResetTokens.InsertOneAsync(token);
        return token;
    }

    public async Task<PasswordResetToken?> GetValidResetTokenAsync(string email, string token) =>
        await _db.PasswordResetTokens
            .Find(t => t.Email == email
                       && t.Token == token
                       && !t.IsUsed
                       && t.ExpiresAt > DateTime.UtcNow)
            .FirstOrDefaultAsync();

    public async Task MarkResetTokenUsedAsync(string tokenId)
    {
        var update = Builders<PasswordResetToken>.Update.Set(t => t.IsUsed, true);
        await _db.PasswordResetTokens.UpdateOneAsync(t => t.Id == tokenId, update);
    }

    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var resetToken = await GetValidResetTokenAsync(email, token);
        if (resetToken == null) return false;

        var user = await _db.Users.Find(u => u.Email == email).FirstOrDefaultAsync();
        if (user == null) return false;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _db.Users.ReplaceOneAsync(u => u.Id == user.Id, user);
        await MarkResetTokenUsedAsync(resetToken.Id);
        return true;
    }
}