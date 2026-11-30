using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.BusinessLogic.Menus;

internal static class ReglasReceta
{
    public static string? Validar(RecetaDto receta)
    {
        if (receta.IdProductoMenu <= 0)
        {
            return Mensajes.RecetaProductoInvalido;
        }

        if (receta.Ingredientes.Count == 0)
        {
            return Mensajes.RecetaSinIngredientes;
        }

        if (receta.Ingredientes.Any(i => i.IdProducto <= 0
                                         || i.CantidadUtilizada <= 0
                                         || i.CantidadUtilizada > 999999999m
                                         || decimal.Round(i.CantidadUtilizada, 3) != i.CantidadUtilizada))
        {
            return Mensajes.RecetaCantidadInvalida;
        }

        if (receta.Ingredientes.GroupBy(i => i.IdProducto).Any(g => g.Count() > 1))
        {
            return Mensajes.RecetaIngredienteRepetido;
        }

        return null;
    }
}
