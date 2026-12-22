using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Models;
using ProductRentingSystem.Services;
using ProductRentingSystem.ViewModels;
using System.Security.Claims;

namespace ProductRentingSystem.Controllers;

[Authorize(Roles = "Customer")]
public class RentalController : Controller
{
    private readonly IProductService _productService;
    private readonly IRentalService _rentalService;
    private readonly IPaymentService _paymentService;
    private readonly IUserService _userService;
    private readonly INotificationService _notificationService;

    public RentalController(IProductService productService, IRentalService rentalService,
        IPaymentService paymentService, IUserService userService, INotificationService notificationService)
    {
        _productService = productService;
        _rentalService = rentalService;
        _paymentService = paymentService;
        _userService = userService;
        _notificationService = notificationService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Booking(string id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null) return NotFound();

        return View(new RentalViewModel
        {
            ProductId = product.Id,
            ProductTitle = product.Title,
            DailyRate = product.PricePerDay,
            SecurityDeposit = product.SecurityDeposit
        });
    }

    [HttpPost]
    public async Task<IActionResult> Booking(RentalViewModel model)
    {
        var product = await _productService.GetByIdAsync(model.ProductId);
        if (product == null) return NotFound();

        if (model.EndDate < model.StartDate)
        {
            ModelState.AddModelError("", "End date must be after start date.");
            return View(model);
        }

        if (model.StartDate < DateTime.Today)
        {
            ModelState.AddModelError("", "Start date cannot be in the past.");
            return View(model);
        }

        var available = await _rentalService.IsProductAvailableAsync(model.ProductId, model.StartDate, model.EndDate);
        if (!available)
        {
            ModelState.AddModelError("", "Product is not available for selected dates.");
            return View(model);
        }

        var rental = new Rental
        {
            ProductId = model.ProductId,
            CustomerId = UserId,
            OwnerId = product.OwnerId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            TotalDays = model.TotalDays,
            DailyRate = model.DailyRate,
            SubTotal = model.SubTotal,
            SecurityDeposit = model.SecurityDeposit,
            TotalAmount = model.TotalAmount,
            DeliveryAddress = model.DeliveryAddress,
            Notes = model.Notes,
            Status = "Pending"
        };

        await _rentalService.CreateAsync(rental);
        await _notificationService.CreateAsync(product.OwnerId, "New Rental Request",
            $"New rental request for {product.Title}", "Info", "/Owner/RentalRequests");

        return RedirectToAction("Checkout", new { rentalId = rental.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(string rentalId)
    {
        var rental = await _rentalService.GetByIdAsync(rentalId);
        if (rental == null || rental.CustomerId != UserId) return NotFound();

        var product = await _productService.GetByIdAsync(rental.ProductId);
        var user = await _userService.GetByIdAsync(UserId);

        var vm = CheckoutViewModel.FromEntities(rental, product, user);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessPayment(CheckoutViewModel model)
    {
        var rental = await _rentalService.GetByIdAsync(model.RentalId);
        if (rental == null || rental.CustomerId != UserId) return NotFound();

        // Conditional validation for Card
        if (model.PaymentMethod == "Card")
        {
            if (string.IsNullOrWhiteSpace(model.CardNumber))
                ModelState.AddModelError(nameof(model.CardNumber), "Card number is required.");
            if (string.IsNullOrWhiteSpace(model.CardHolderName))
                ModelState.AddModelError(nameof(model.CardHolderName), "Cardholder name is required.");
            if (string.IsNullOrWhiteSpace(model.ExpiryDate))
                ModelState.AddModelError(nameof(model.ExpiryDate), "Expiry date is required.");
            if (string.IsNullOrWhiteSpace(model.Cvv))
                ModelState.AddModelError(nameof(model.Cvv), "CVV is required.");
        }

        if (!ModelState.IsValid)
        {
            // Rehydrate display fields
            var product = await _productService.GetByIdAsync(rental.ProductId);
            var user = await _userService.GetByIdAsync(UserId);
            var vm = CheckoutViewModel.FromEntities(rental, product, user);
            vm.PaymentMethod = model.PaymentMethod;
            return View("Checkout", vm);
        }

        var payment = new Payment
        {
            RentalId = rental.Id,
            CustomerId = UserId,
            OwnerId = rental.OwnerId,
            Amount = rental.TotalAmount,
            Method = model.PaymentMethod,
            Status = "Completed"
        };

        await _paymentService.CreateAsync(payment);
        await _paymentService.UpdateStatusAsync(payment.Id, "Completed");

        await _notificationService.CreateAsync(
            rental.OwnerId,
            "Payment Received",
            $"Payment of ${rental.TotalAmount} received for rental #{rental.Id[..8]}.",
            "Success",
            "/Owner/Earnings");

        return RedirectToAction("PaymentSuccess", new { rentalId = rental.Id });
    }
    public async Task<IActionResult> PaymentSuccess(string rentalId)
    {
        var rental = await _rentalService.GetByIdAsync(rentalId);
        if (rental == null || rental.CustomerId != UserId) return NotFound();
        return View(rental);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(string id)
    {
        var rental = await _rentalService.GetByIdAsync(id);
        if (rental == null || rental.CustomerId != UserId) return NotFound();

        if (rental.Status is "Active" or "Completed") return BadRequest();

        await _rentalService.UpdateStatusAsync(id, "Cancelled");
        TempData["Success"] = "Rental cancelled.";
        return RedirectToAction("MyRentals", "Customer");
    }
}