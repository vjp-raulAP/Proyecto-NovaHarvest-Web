using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public List<Surplus> Surpluses {get ; private set; }= [];

    public string? Product {get; private set; }
    public string? Category {get; private set; }
    public string? Village {get; private set; }
    public bool HideOutOfStock {get; private set; }


    public string[] Categories => Catalog.Categories;
    public string[] Villages => Catalog.Villages;


    public void OnGet(string? product, string? category, string? village , bool hideOutOfStock)
    {
        Product = product;
        Category = category;
        Village = village;
        HideOutOfStock = hideOutOfStock;

        Surpluses = Catalog.Filter(product, category, village, hideOutOfStock);
    }
}