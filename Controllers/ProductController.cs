using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Services;

namespace ProductRentingSystem.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService) => _productService = productService;

    public async Task<IActionResult> Details(string id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    public async Task<IActionResult> Search(string? keyword, string? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var products = await _productService.SearchAsync(keyword, categoryId, minPrice, maxPrice);
        ViewBag.Categories = await _productService.GetCategoriesAsync();
        ViewBag.Keyword = keyword;
        ViewBag.CategoryId = categoryId;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        return View(products);
    }
}