namespace NovaHarvest.Web.Models;

public class Surplus

{

    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;

    private const int ShelfLifeDays = 7;

    private const int LowStockKg = 50;

    public int Id { get; set; }

    public string Category { get; set; } = "";
    public string Product { get; set;} = "";
    public string Producer { get; set; } = "";

    public string Village { get; set; } = "";

    public DateTime HarvestDate { get; set; }

    public int AvailableKg { get; set; }
    public int ReservedKg {get; set; }

    public decimal PricePerKg {get; set; }

    public string? Note { get; set; }

    /// <summary>
    /// Calculo de kilos restantes descontando los kilos reservados
    /// </summary>
    public int RemainingKg => AvailableKg - ReservedKg;

    /// <summary>
    /// Calculo  fecha limite de consumo sumando 7 dias a la fecha de cosecha.
    /// </summary>
    public DateTime ConsumeBefore => HarvestDate.AddDays(ShelfLifeDays);

    /// <summary>
    /// Calculo de los días que quedan hasta la fecha limite para consumo
    /// </summary>
    public int DaysToConsume => (ConsumeBefore - DateTime.Today).Days;

    ///<summary>
    /// booleano para ver si el excedente es urgente o no segun días restantes y kilos disponibles
    /// </summary>
    
    public bool IsUrgent => DaysToConsume <= 2 && RemainingKg > 0;

    /// <summary>
    /// Vemos si excedente ni tiene kilos restantes
    /// </summary>

    public bool IsOutOfStock => RemainingKg <= 0;

    /// <summary>
    /// Calculo de precio por kilo aplicandole descuento 30%
    /// </summary>
    public decimal DiscountedPricePerKg =>  PricePerKg - (PricePerKg * SurplusDiscount);

    /// <summary>
    /// Calculo cajas completas (5kg) que se pueden hacer
    /// </summary>
    public int FullBoxes =>  RemainingKg / BoxKg;

    /// <summary>
    /// Calculo resto kilos sobrantes
    /// </summary>
    public int LooseKg => RemainingKg % BoxKg;

    /// <summary>
    /// Valor total excedente con el pvp rebajado
    /// </summary>
    public decimal TotalValue => RemainingKg * DiscountedPricePerKg;

    /// <summary>
    /// Estado excedente según kilos restantes
    /// </summary>
    public string Status => RemainingKg <= 0 ? "Agotado" : RemainingKg < LowStockKg ? "¡Ultimos kilos!" : "Disponible";

    /// <summary>
    /// Indica el texto que se muestra en el botón de reserva.
    /// </summary>
    public string TextoBoton => IsOutOfStock ? "Agotado" : "Reservar";
    

}