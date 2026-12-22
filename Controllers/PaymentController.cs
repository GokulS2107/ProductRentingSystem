using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRentingSystem.Services;
using System.Security.Claims;

namespace ProductRentingSystem.Controllers;

[Authorize(Roles = "Customer")]
public class PaymentController : Controller
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService) => _paymentService = paymentService;

    public async Task<IActionResult> History()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var payments = await _paymentService.GetByCustomerAsync(userId);
        return View(payments);
    }
}