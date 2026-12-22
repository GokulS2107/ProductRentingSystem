using System.ComponentModel.DataAnnotations;

namespace ProductRentingSystem.ViewModels;

public class RentalViewModel
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public decimal DailyRate { get; set; }
    public decimal SecurityDeposit { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(2);

    [Display(Name = "Delivery Address")]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    // Computed values (used in the Booking view for live price preview)
    public int TotalDays =>
        EndDate >= StartDate ? (EndDate - StartDate).Days + 1 : 0;

    public decimal SubTotal => TotalDays * DailyRate;

    public decimal TotalAmount => SubTotal + SecurityDeposit;
}