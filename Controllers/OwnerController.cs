using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Models;
using ProductRentingSystem.Services;
using ProductRentingSystem.ViewModels;
using System.Security.Claims;

namespace ProductRentingSystem.Controllers;

[Authorize(Roles = "Owner")]
public class OwnerController : Controller
{
    private readonly IProductService _productService;
    private readonly IRentalService _rentalService;
    private readonly IPaymentService _paymentService;
    private readonly IUserService _userService;
    private readonly INotificationService _notificationService;

    public OwnerController(IProductService productService, IRentalService rentalService,
        IPaymentService paymentService, IUserService userService, INotificationService notificationService)
    {
        _productService = productService;
        _rentalService = rentalService;
        _paymentService = paymentService;
        _userService = userService;
        _notificationService = notificationService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Dashboard()
    {
        var user = await _userService.GetByIdAsync(UserId);
        if (user is { IsApproved: false })
            return View("PendingApproval");

        var products = await _productService.GetByOwnerAsync(UserId);
        var rentals = await _rentalService.GetByOwnerAsync(UserId);
        var earnings = await _paymentService.GetOwnerEarningsAsync(UserId);

        ViewBag.TotalProducts = products.Count;
        ViewBag.ActiveRentals = rentals.Count(r => r.Status == "Active" || r.Status == "Approved");
        ViewBag.PendingRequests = rentals.Count(r => r.Status == "Pending");
        ViewBag.TotalEarnings = earnings;
        return View(rentals.OrderByDescending(r => r.CreatedAt).Take(5).ToList());
    }

    public async Task<IActionResult> MyProducts()
    {
        var products = await _productService.GetByOwnerAsync(UserId);
        return View(products);
    }

    public async Task<IActionResult> AddProduct()
    {
        ViewBag.Categories = await _productService.GetCategoriesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(ProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _productService.GetCategoriesAsync();
            return View(model);
        }

        var user = await _userService.GetByIdAsync(UserId);
        if (user is { IsApproved: false })
            return Forbid();

        var imageUrl = model.ImageUrl;
        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var stream = new FileStream(path, FileMode.Create);
            await model.ImageFile.CopyToAsync(stream);
            imageUrl = "/uploads/products/" + fileName;
        }

        var product = new Product
        {
            Title = model.Title,
            Description = model.Description,
            CategoryId = model.CategoryId,
            OwnerId = UserId,
            PricePerDay = model.PricePerDay,
            PricePerWeek = model.PricePerWeek,
            PricePerMonth = model.PricePerMonth,
            SecurityDeposit = model.SecurityDeposit,
            Location = model.Location,
            StockQuantity = model.StockQuantity,
            ImageUrl = string.IsNullOrEmpty(imageUrl) ? "/images/banner.jpg" : imageUrl,
            IsApproved = false // Admin approval required
        };

        await _productService.CreateAsync(product);
        TempData["Success"] = "Product submitted for admin approval!";
        return RedirectToAction("MyProducts");
    }

    public async Task<IActionResult> EditProduct(string id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null || product.OwnerId != UserId) return NotFound();
        ViewBag.Categories = await _productService.GetCategoriesAsync();

        return View(new ProductViewModel
        {
            Id = product.Id,
            Title = product.Title,
            Description = product.Description,
            CategoryId = product.CategoryId,
            PricePerDay = product.PricePerDay,
            PricePerWeek = product.PricePerWeek,
            PricePerMonth = product.PricePerMonth,
            SecurityDeposit = product.SecurityDeposit,
            Location = product.Location,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditProduct(string id, ProductViewModel model)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null || product.OwnerId != UserId) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _productService.GetCategoriesAsync();
            return View(model);
        }

        product.Title = model.Title;
        product.Description = model.Description;
        product.CategoryId = model.CategoryId;
        product.PricePerDay = model.PricePerDay;
        product.PricePerWeek = model.PricePerWeek;
        product.PricePerMonth = model.PricePerMonth;
        product.SecurityDeposit = model.SecurityDeposit;
        product.Location = model.Location;
        product.StockQuantity = model.StockQuantity;

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/products", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var stream = new FileStream(path, FileMode.Create);
            await model.ImageFile.CopyToAsync(stream);
            product.ImageUrl = "/uploads/products/" + fileName;
        }
        else if (!string.IsNullOrEmpty(model.ImageUrl))
        {
            product.ImageUrl = model.ImageUrl;
        }

        await _productService.UpdateAsync(id, product);
        TempData["Success"] = "Product updated successfully!";
        return RedirectToAction("MyProducts");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(string id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null || product.OwnerId != UserId) return NotFound();
        await _productService.DeleteAsync(id);
        TempData["Success"] = "Product deleted.";
        return RedirectToAction("MyProducts");
    }

    public async Task<IActionResult> RentalRequests()
    {
        var rentals = await _rentalService.GetByOwnerAsync(UserId);
        var products = (await _productService.GetAllAsync()).ToDictionary(p => p.Id);
        var users = (await _userService.GetAllAsync()).ToDictionary(u => u.Id);
        ViewBag.Products = products;
        ViewBag.Users = users;
        return View(rentals);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveRental(string id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental == null || rental.OwnerId != UserId) return NotFound();

        await _rentalService.UpdateStatusAsync(id, "Approved");
        await _notificationService.CreateAsync(rental.CustomerId, "Rental Approved",
            $"Your rental request has been approved!", "Success", "/Customer/MyRentals");

        TempData["Success"] = "Rental approved.";
        return RedirectToAction("RentalRequests");
    }

    [HttpPost]
    public async Task<IActionResult> RejectRental(string id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental == null || rental.OwnerId != UserId) return NotFound();

        await _rentalService.UpdateStatusAsync(id, "Rejected");
        await _notificationService.CreateAsync(rental.CustomerId, "Rental Rejected",
            $"Your rental request was rejected.", "Warning", "/Customer/MyRentals");

        TempData["Success"] = "Rental rejected.";
        return RedirectToAction("RentalRequests");
    }

    public async Task<IActionResult> RentalDetails(string id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental == null || rental.OwnerId != UserId) return NotFound();
        ViewBag.Product = await _productService.GetByIdAsync(rental.ProductId);
        ViewBag.Customer = await _userService.GetByIdAsync(rental.CustomerId);
        return View(rental);
    }

    public async Task<IActionResult> Earnings()
    {
        var payments = await _paymentService.GetByOwnerAsync(UserId);
        ViewBag.Total = payments.Where(p => p.Status == "Completed").Sum(p => p.Amount);
        ViewBag.Pending = payments.Where(p => p.Status == "Pending").Sum(p => p.Amount);
        return View(payments);
    }
}