

namespace NovaHarvest.Web.Models;


public static class Catalog
{
    public static readonly string[] Categories = [ "Fruta", "Frutos secos", "Hortalizas"];
    public static readonly string[] Villages = [ "Cabezuela del Valle", "Piornal", "Navaconcejo", "Cabezuela del Valle","Jerte", "Tornavacas"];

    public static List<Surplus> Surpluses { get; } = 
    [
        new Surplus
        {
            Id = 1,
            Product = "Cereza Picota",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-2),
            AvailableKg = 343,
            ReservedKg = 120,
            PricePerKg = 3.20m,
            Note = "<b>Recoger antes de las 14:00</b>"
        },
        new Surplus
        {
            Id = 2,
            Product = "Castaña",
            Category = "Frutos Secos",
            Producer = "Finca El Robledo",
            Village = "Piornal",
            HarvestDate = DateTime.Today.AddDays(-6),
            AvailableKg = 180,
            ReservedKg = 150,
            PricePerKg = 2.80m,
            Note = null
        },
        new Surplus
        {
            Id = 3,
            Product = "Higo",
            Category = "Fruta",
            Producer = "Casa Tomasa",
            Village = "Navaconcejo",
            HarvestDate = DateTime.Today.AddDays(-1),
            AvailableKg = 60,
            ReservedKg = 60,
            PricePerKg = 4.50m,
            Note = "Muy maduros: ideales para mermeladas"
        },
        new Surplus
        {
            Id = 4,
            Product = "Ciruela Claudia",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-5),
            AvailableKg = 95,
            ReservedKg = 20,
            PricePerKg = 1.90m,
            Note = null
        },
        new Surplus
        {
            Id = 5,
            Product = "Pimiento",
            Category = "Hortalizas",
            Producer = "Hermanos Sanchez",
            Village = "Jerte",
            HarvestDate = DateTime.Today.AddDays(-3),
            AvailableKg = 120,
            ReservedKg = 0,
            PricePerKg = 1.40m,
            Note = "Calibre pequeño"
        },
        new Surplus
        {
            Id = 6,
            Product = "Nuez",
            Category = "Frutos Secos",
            Producer = "Finca el Robledo",
            Village = "Tornavacas",
            HarvestDate = DateTime.Today,
            AvailableKg = 45,
            ReservedKg = 5,
            PricePerKg = 6.00m,
            Note = null
        }
    ];

    ///<summary>
    /// Buscar un excedente por su identificador "Id".
    /// </summary>
    
    public static Surplus? FindById(int id) => Surpluses.FirstOrDefault(surplus => surplus.Id == id);

    /// <summary>
    ///  /// <param name="status"> Estado de execedentes</param>
    /// <returns> Devuelve el nº de excedentes que cumpla el estado</returns>
    /// </summary>
   
    public static int  CountByStatus(string status)
    {
        int count = 0;
        foreach (Surplus surplus in Surpluses)
        {
            if(surplus.Status == status)
            {
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// Calculo valor total de todos los excedentes
    ///  <returns>total</returns>
    /// </summary>
   
    public static decimal CalculateTotalValue()
    {
        decimal total = 0;
        foreach (Surplus surplus in Surpluses)
        {
            total += surplus.TotalValue;
        }
        return total;
    }

    /// <summary>
    /// metodo encontrar el excedente e menor dia de consumo
    /// </summary>
    /// <returns>mostUrgent</returns>
    public static Surplus? FindMostUrgent()
    {
        Surplus? mostUrgent = null;

        foreach (Surplus surplus in Surpluses)
        {
            if(!surplus.IsOutOfStock && (mostUrgent == null || surplus.DaysToConsume < mostUrgent.DaysToConsume))
            {
                mostUrgent = surplus;
            }
        }
        return mostUrgent;
    }
    /// <summary>
    /// Metodo para filtrar por producto, categoria, pueblo o disponibilidad
    /// </summary>
    /// <param name="product"></param>
    /// <param name="category"></param>
    /// <param name="village"></param>
    /// <param name="hideOutOfStock"></param>
    /// <returns></returns>

    public static List<Surplus> Filter(string? product, string? category, string? village, bool hideOutOfStock)
    {
        List<Surplus> filteredSurpluses = [];
        foreach(Surplus surplus in Surpluses)
        {
            bool matches = true;

            if (!string.IsNullOrWhiteSpace(product) && surplus.Product.IndexOf(product, StringComparison.OrdinalIgnoreCase) < 0)
            {
                matches = false;
            }
            if (!string.IsNullOrWhiteSpace(category) && surplus.Category != category)
            {
                matches = false;
            }
            if (!string.IsNullOrWhiteSpace(village) && surplus.Village != village)
            {
                matches = false;
            }
            if (hideOutOfStock && surplus.IsOutOfStock)
            {
                matches = false;
            }

            if (matches)
            {
                filteredSurpluses.Add(surplus);
            }
        }
        return filteredSurpluses;
    }
    
}