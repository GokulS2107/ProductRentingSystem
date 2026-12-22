using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using ProductRentingSystem.Data;
using ProductRentingSystem.Models;
using ProductRentingSystem.Services;
using System.Security.Claims;

namespace ProductRentingSystem.Controllers;

[Authorize(Roles = "Customer")]
public class CustomerController : Controller
{
    private readonly IProductService _productService;
    private readonly IRentalService _rentalService;
    private readonly MongoDbContext _db;
    private readonly INotificationService _notificationService;

    public CustomerController(
        IProductService productService,
        IRentalService rentalService,
        MongoDbContext db,
        INotificationService notificationService)
    {
        _productService = productService;
        _rentalService = rentalService;
        _db = db;
        _notificationService = notificationService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Dashboard()
    {
        var rentals = await _rentalService.GetByCustomerAsync(UserId);
        ViewBag.Active = rentals.Count(r => r.Status == "Active" || r.Status == "Approved");
        ViewBag.Completed = rentals.Count(r => r.Status == "Completed");
        ViewBag.TotalSpent = rentals.Where(r => r.Status == "Completed").Sum(r => r.TotalAmount);
        return View(rentals);
    }

    public async Task<IActionResult> BrowseProducts(string? keyword, string? categoryId)
    {
        var products = string.IsNullOrEmpty(keyword) && string.IsNullOrEmpty(categoryId)
            ? await _productService.GetApprovedAsync()
            : await _productService.SearchAsync(keyword, categoryId, null, null);

        ViewBag.Categories = await _productService.GetCategoriesAsync();
        ViewBag.Keyword = keyword;
        ViewBag.CategoryId = categoryId;
        return View(products);
    }

    public async Task<IActionResult> ProductDetails(string id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();

        ViewBag.Reviews = await _db.Reviews
            .Find(r => r.ProductId == id)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.Owner = await _db.Users.Find(u => u.Id == product.OwnerId).FirstOrDefaultAsync();
        return View(product);
    }

    public async Task<IActionResult> MyRentals()
    {
        var rentals = await _rentalService.GetByCustomerAsync(UserId);
        var products = await _productService.GetAllAsync();
        ViewBag.Products = products.ToDictionary(p => p.Id);
        return View(rentals);
    }

    public async Task<IActionResult> RentalDetails(string id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental == null || rental.CustomerId != UserId) return NotFound();
        ViewBag.Product = await _productService.GetByIdAsync(rental.ProductId);
        return View(rental);
    }

    public async Task<IActionResult> Wishlist()
    {
        var wishlist = await _db.Wishlists.Find(w => w.CustomerId == UserId).ToListAsync();
        var productIds = wishlist.Select(w => w.ProductId).ToList();
        var products = await _db.Products.Find(p => productIds.Contains(p.Id)).ToListAsync();
        return View(products);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleWishlist(string productId)
    {
        var existing = await _db.Wishlists
            .Find(w => w.CustomerId == UserId && w.ProductId == productId)
            .FirstOrDefaultAsync();

        if (existing != null)
            await _db.Wishlists.DeleteOneAsync(w => w.Id == existing.Id);
        else
            await _db.Wishlists.InsertOneAsync(new Wishlist { CustomerId = UserId, ProductId = productId });

        return Json(new { success = true, inWishlist = existing == null });
    }

    [HttpPost]
    public async Task<IActionResult> SubmitReview(string rentalId, int rating, string comment)
    {
        var rental = await _rentalService.GetByIdAsync(rentalId);
        if (rental == null || rental.CustomerId != UserId || rental.Status != "Completed")
            return BadRequest();

        var user = await _db.Users.Find(u => u.Id == UserId).FirstOrDefaultAsync();
        var review = new Review
        {
            ProductId = rental.ProductId,
            RentalId = rentalId,
            CustomerId = UserId,
            CustomerName = user?.FullName ?? "Customer",
            Rating = rating,
            Comment = comment
        };
        await _db.Reviews.InsertOneAsync(review);

        // Recalculate average rating
        var all = await _db.Reviews.Find(r => r.ProductId == rental.ProductId).ToListAsync();
        var avg = all.Average(r => r.Rating);
        var update = Builders<Product>.Update
            .Set(p => p.AverageRating, Math.Round(avg, 1))
            .Set(p => p.ReviewCount, all.Count);
        await _db.Products.UpdateOneAsync(p => p.Id == rental.ProductId, update);

        return RedirectToAction("MyReviews");
    }

    public async Task<IActionResult> MyReviews()
    {
        var reviews = await _db.Reviews
            .Find(r => r.CustomerId == UserId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

        var products = await _productService.GetAllAsync();
        ViewBag.Products = products.ToDictionary(p => p.Id);
        return View(reviews);
    }
}