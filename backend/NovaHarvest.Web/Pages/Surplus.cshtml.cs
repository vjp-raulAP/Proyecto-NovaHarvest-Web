using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class SurplusModel : PageModel
{
private const decimal SurplusDiscount = 0.30m;
private const int BoxKg = 5;

private const int ShelfLifeDays = 7;

private const int LowStockKg = 50;

    public Surplus Surplus{ get; private set; } = null!;
    
    public int RemainingKg { get; private set; }

    public DateTime ConsumeBefore { get; private set; }

    public int DaysToConsume { get; private set; }

    public decimal DiscountedPricePerKg { get; private set; }

    public int FullBoxes { get; private set; }

    public int LooseKg { get; private set;}

    public decimal TotalValue { get; private set; }

    public string Status { get; private set; } = "";

    public bool IsUrgent { get; private set; }

    public bool IsOutOfStock { get; private set; }

    public string TextoBoton { get; private set; } = "";

    //Calculo de los kilos disponibles . Seria Availablekg-ReservedKg
    public IActionResult OnGet(int id)
        {

            //busco excedente por id
            Surplus? surplus = Catalog.FindById(id);
            //compruebo si existe. si no existe defuelve error 404
            if (surplus is null)
            {
               return NotFound(); 
            }

            Surplus = surplus;

            
            RemainingKg = Surplus.AvailableKg - Surplus.ReservedKg;

            ConsumeBefore = Surplus.HarvestDate.AddDays(ShelfLifeDays);

            DaysToConsume = (ConsumeBefore - DateTime.Today).Days;
            
            IsUrgent = DaysToConsume <= 2 && RemainingKg > 0;

            IsOutOfStock = RemainingKg <= 0;

            TextoBoton = IsOutOfStock ? "Agotado" : "Reservar";

            DiscountedPricePerKg = Surplus.PricePerKg - (Surplus.PricePerKg * SurplusDiscount);

            FullBoxes = RemainingKg / BoxKg;

            LooseKg = RemainingKg % BoxKg;
            
            TotalValue = RemainingKg * DiscountedPricePerKg;

            if(RemainingKg <= 0)
                {
                   Status = "Agotado"; 
                }
            else if (RemainingKg <= LowStockKg)
                {
                    Status = "¡Ultimos kilos!";
                }
            else
                {
                    Status = "Disponible";
                }
         return Page();
        }
    
}
