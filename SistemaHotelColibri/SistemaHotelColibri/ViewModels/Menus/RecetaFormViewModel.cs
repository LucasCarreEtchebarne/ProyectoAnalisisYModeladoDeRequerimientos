using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.ViewModels.Menus;

public class RecetaFormViewModel
{
    public int IdProductoMenu { get; set; }
    public List<IngredienteFormViewModel> Ingredientes { get; set; } = [];

    public RecetaDto ADto() => new()
    {
        IdProductoMenu = IdProductoMenu,
        Ingredientes = Ingredientes
            .Where(i => i.IdProducto > 0)
            .Select(i => new IngredienteRecetaDto { IdProducto = i.IdProducto, CantidadUtilizada = i.CantidadUtilizada ?? 0 })
            .ToList()
    };
}

public class IngredienteFormViewModel
{
    public int IdProducto { get; set; }
    public decimal? CantidadUtilizada { get; set; }
}
