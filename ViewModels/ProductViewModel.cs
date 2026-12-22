using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProductRentingSystem.ViewModels;

public class ProductViewModel
{
    public string? Id { get; set; }

    [Required] public string Title { get; set; } = string.Empty;
    [Required] public string Description { get; set; } = string.Empty;
    [Required] public string CategoryId { get; set; } = string.Empty;
    [Required, Range(1, 100000)] public decimal PricePerDay { get; set; }
    public decimal? PricePerWeek { get; set; }
    public decimal? PricePerMonth { get; set; }
    [Required, Range(0, 100000)] public decimal SecurityDeposit { get; set; }
    public string Location { get; set; } = string.Empty;
    public int StockQuantity { get; set; } = 1;
    public string ImageUrl { get; set; } = string.Empty;
    public IFormFile? ImageFile { get; set; }
}