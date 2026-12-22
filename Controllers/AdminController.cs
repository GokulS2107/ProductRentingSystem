using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Services;
using ProductRentingSystem.ViewModels;

namespace ProductRentingSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserService _userService;
    private readonly IProductService _productService;
    private readonly IRentalService _rentalService;
    private readonly IPaymentService _paymentService;

    public AdminController(IUserService userService, IProductService productService,
        IRentalService rentalService, IPaymentService paymentService)
    {
        _userService = userService;
        _productService = productService;
        _rentalService = rentalService;
        _paymentService = paymentService;
    }

    public async Task<IActionResult> Dashboard()
    {
        var users = await _userService.GetAllAsync();
        var products = await _productService.GetAllAsync();
        var rentals = await _rentalService.GetAllAsync();
        var payments = await _paymentService.GetAllAsync();

        var vm = new DashboardViewModel
        {
            TotalProducts = products.Count,
            TotalRentals = rentals.Count,
            ActiveRentals = rentals.Count(r => r.Status is "Active" or "Approved"),
            TotalEarnings = payments.Where(p => p.Status == "Completed").Sum(p => p.Amount),
            TotalCustomers = users.Count(u => u.Role == "Customer"),
            TotalOwners = users.Count(u => u.Role == "Owner"),
            PendingOwners = users.Count(u => u.Role == "Owner" && !u.IsApproved),
            PendingProducts = products.Count(p => !p.IsApproved),
            RecentRentals = rentals.OrderByDescending(r => r.CreatedAt).Take(8).ToList()
        };

        return View(vm);
    }

    public async Task<IActionResult> ManageUsers() =>
        View(await _userService.GetByRoleAsync("Customer"));

    public async Task<IActionResult> ManageOwners() =>
        View(await _userService.GetByRoleAsync("Owner"));

    [HttpPost]
    public async Task<IActionResult> ApproveOwner(string id)
    {
        await _userService.ApproveOwnerAsync(id);
        TempData["Success"] = "Owner approved.";
        return RedirectToAction("ManageOwners");
    }

    [HttpPost]
    public async Task<IActionResult> ToggleUser(string id)
    {
        await _userService.ToggleActiveAsync(id);
        TempData["Success"] = "User status updated.";
        return RedirectToAction("ManageUsers");
    }

    public async Task<IActionResult> ManageProducts() =>
        View(await _productService.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> ApproveProduct(string id)
    {
        await _productService.ApproveAsync(id);
        TempData["Success"] = "Product approved.";
        return RedirectToAction("ManageProducts");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(string id)
    {
        await _productService.DeleteAsync(id);
        TempData["Success"] = "Product deleted.";
        return RedirectToAction("ManageProducts");
    }

    public async Task<IActionResult> ManageRentals() =>
        View(await _rentalService.GetAllAsync());

    public async Task<IActionResult> ManagePayments() =>
        View(await _paymentService.GetAllAsync());

    public async Task<IActionResult> ManageCategories()
    {
        ViewBag.Categories = await _productService.GetCategoriesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory(string name, string description, string icon)
    {
        await _productService.CreateCategoryAsync(new Models.Category
        {
            Name = name,
            Description = description,
            Icon = string.IsNullOrEmpty(icon) ? "bi-box" : icon
        });
        TempData["Success"] = "Category added.";
        return RedirectToAction("ManageCategories");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(string id)
    {
        await _productService.DeleteCategoryAsync(id);
        TempData["Success"] = "Category deleted.";
        return RedirectToAction("ManageCategories");
    }

    public async Task<IActionResult> Reports()
    {
        var rentals = await _rentalService.GetAllAsync();
        var payments = await _paymentService.GetAllAsync();
        ViewBag.RentalsByMonth = rentals.GroupBy(r => r.CreatedAt.ToString("yyyy-MM"))
            .OrderByDescending(g => g.Key)
            .Take(12)
            .Select(g => new { Month = g.Key, Count = g.Count() })
            .ToList();
        ViewBag.Revenue = payments.Where(p => p.Status == "Completed").Sum(p => p.Amount);
        ViewBag.TotalRentals = rentals.Count;
        ViewBag.Completed = rentals.Count(r => r.Status == "Completed");
        return View();
    }
}