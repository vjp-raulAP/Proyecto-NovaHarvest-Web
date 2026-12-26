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

     public Surplus Surplus{ get; private set; } = new Surplus
    {
        Product = "Cereza Picota",
        Producer = "Huerta Los Castaños",
        Village = "Cabezuela del Valle",
        HarvestDate = DateTime.Today.AddDays(-6),
        AvailableKg = 343,
        ReservedKg = 120,
        PricePerKg = 3.20m,
        Note = "<b>Recoger antes de las 14:00</b>"
    };
    public int RemainingKg { get; set; }

    public DateTime ConsumeBefore { get; set; }

    public int DaysToConsume { get; set; }

    public decimal DiscountedPricePerKg { get; set; }

    public int FullBoxes { get; set; }

    public int LooseKg { get; set;}

    public decimal TotalValue { get; set; }

    public string Status { get; set; } = "";

    public bool IsUrgent { get; set; }

    public bool IsOutOfStock { get; set; }

    public string TextoBoton { get; set; } = "";

    //Calculo de los kilos disponibles . Seria Availablekg-ReservedKg
    public void OnGet()
        {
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
        }
    

}
