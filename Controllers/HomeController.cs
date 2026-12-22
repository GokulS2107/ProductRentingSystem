using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Services;

namespace ProductRentingSystem.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService) => _productService = productService;

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetApprovedAsync();
        return View(products);
    }

    public IActionResult About() => View();
    public IActionResult Contact() => View();
    public IActionResult Privacy() => View();
}