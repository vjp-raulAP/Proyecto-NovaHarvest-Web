using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public List<Surplus> Surpluses {get ; private set; }= [];

    public void OnGet()
    {
        Surpluses = Catalog.Surpluses;
    }
}