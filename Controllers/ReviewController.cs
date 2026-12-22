using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ProductRentingSystem.Data;

namespace ProductRentingSystem.Controllers;

public class ReviewController : Controller
{
    private readonly MongoDbContext _db;
    public ReviewController(MongoDbContext db) => _db = db;

    public async Task<IActionResult> ProductReviews(string productId)
    {
        var reviews = await _db.Reviews.Find(r => r.ProductId == productId)
            .SortByDescending(r => r.CreatedAt).ToListAsync();
        return View(reviews);
    }
}