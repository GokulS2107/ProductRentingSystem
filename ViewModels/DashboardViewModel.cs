namespace ProductRentingSystem.ViewModels;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalRentals { get; set; }
    public int ActiveRentals { get; set; }
    public decimal TotalEarnings { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalOwners { get; set; }
    public int PendingOwners { get; set; }
    public int PendingProducts { get; set; }
    public List<Models.Rental> RecentRentals { get; set; } = new();
}