using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;


namespace NovaHarvest.Web.Pages;

public class IndexModel : PageModel
{
    public int TotalSurpluses {get; private set; }
    public int AvailableCount {get; private set; }
    public int LowKilosCount {get; private set; }
    public int SoldOutCount {get; private set; }
    public decimal TotalValue {get; private set; }
    public Surplus? MostUrgent {get; private set; }

    public void OnGet()
    {
        TotalSurpluses = Catalog.Surpluses.Count;
        AvailableCount = Catalog.CountByStatus("Disponible");
        LowKilosCount = Catalog.CountByStatus("¡Ultimos kilos!");
        SoldOutCount = Catalog.CountByStatus("Agotado");
        TotalValue = Catalog.CalculateTotalValue();
        MostUrgent = Catalog.FindMostUrgent();
    }
}