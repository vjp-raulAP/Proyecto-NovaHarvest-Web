using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class SurplusModel : PageModel
{


    public Surplus Surplus{ get; private set; } = null!;
    
   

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


           return Page();
           

        }
}