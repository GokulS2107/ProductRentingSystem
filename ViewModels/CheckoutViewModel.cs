using System.ComponentModel.DataAnnotations;
using ProductRentingSystem.Models;

namespace ProductRentingSystem.ViewModels;

/// <summary>
/// View model for the checkout / payment page.
/// Carries the rental summary, product details and available payment methods.
/// </summary>
public class CheckoutViewModel
{
    // ---------- Rental Information ----------
    public string RentalId { get; set; } = string.Empty;

    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }

    [Display(Name = "Total Days")]
    public int TotalDays { get; set; }

    // ---------- Pricing ----------
    [Display(Name = "Daily Rate")]
    [DataType(DataType.Currency)]
    public decimal DailyRate { get; set; }

    [Display(Name = "Subtotal")]
    [DataType(DataType.Currency)]
    public decimal SubTotal { get; set; }

    [Display(Name = "Security Deposit")]
    [DataType(DataType.Currency)]
    public decimal SecurityDeposit { get; set; }

    [Display(Name = "Total Amount")]
    [DataType(DataType.Currency)]
    public decimal TotalAmount { get; set; }

    // ---------- Product Snapshot ----------
    public string ProductId { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public string ProductImage { get; set; } = "/images/banner.jpg";
    public string ProductLocation { get; set; } = string.Empty;

    // ---------- Customer / Delivery ----------
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;

    [Display(Name = "Delivery Address")]
    public string DeliveryAddress { get; set; } = string.Empty;

    // ---------- Payment (form-bound) ----------
    [Required(ErrorMessage = "Please select a payment method.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Card";

    [Display(Name = "Card Number")]
    [CreditCard(ErrorMessage = "Please enter a valid card number.")]
    public string? CardNumber { get; set; }

    [Display(Name = "Name on Card")]
    public string? CardHolderName { get; set; }

    [Display(Name = "Expiry (MM/YY)")]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Use MM/YY format.")]
    public string? ExpiryDate { get; set; }

    [Display(Name = "CVV")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
    public string? Cvv { get; set; }

    // ---------- Available Payment Methods ----------
    public List<PaymentMethodOption> PaymentMethods { get; set; } = new()
    {
        new("Card",   "Credit / Debit Card", "bi-credit-card",         "bi-credit-card-fill"),
        new("UPI",    "UPI",                 "bi-phone",              "bi-phone-fill"),
        new("PayPal", "PayPal",              "bi-paypal",             "bi-paypal"),
        new("Cash",   "Cash on Delivery",    "bi-cash-coin",          "bi-cash-coin")
    };

    // ---------- Helper / Computed ----------
    public bool IsCard => PaymentMethod.Equals("Card", StringComparison.OrdinalIgnoreCase);
    public bool IsUpi => PaymentMethod.Equals("UPI", StringComparison.OrdinalIgnoreCase);
    public bool IsPayPal => PaymentMethod.Equals("PayPal", StringComparison.OrdinalIgnoreCase);
    public bool IsCash => PaymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase);

    /// <summary>Builds a CheckoutViewModel from a Rental + Product + User.</summary>
    public static CheckoutViewModel FromEntities(Rental rental, Product? product, ApplicationUser? user) => new()
    {
        RentalId = rental.Id,
        StartDate = rental.StartDate,
        EndDate = rental.EndDate,
        TotalDays = rental.TotalDays,
        DailyRate = rental.DailyRate,
        SubTotal = rental.SubTotal,
        SecurityDeposit = rental.SecurityDeposit,
        TotalAmount = rental.TotalAmount,
        ProductId = rental.ProductId,
        ProductTitle = product?.Title ?? "Product",
        ProductImage = product?.ImageUrl ?? "/images/banner.jpg",
        ProductLocation = product?.Location ?? string.Empty,
        CustomerName = user?.FullName ?? string.Empty,
        CustomerEmail = user?.Email ?? string.Empty,
        DeliveryAddress = rental.DeliveryAddress ?? string.Empty
    };
}

/// <summary>Represents a selectable payment method option in the UI.</summary>
public class PaymentMethodOption
{
    public string Code { get; set; }
    public string Label { get; set; }
    public string IconOutline { get; set; }
    public string IconSolid { get; set; }

    public PaymentMethodOption(string code, string label, string iconOutline, string iconSolid)
    {
        Code = code;
        Label = label;
        IconOutline = iconOutline;
        IconSolid = iconSolid;
    }
}