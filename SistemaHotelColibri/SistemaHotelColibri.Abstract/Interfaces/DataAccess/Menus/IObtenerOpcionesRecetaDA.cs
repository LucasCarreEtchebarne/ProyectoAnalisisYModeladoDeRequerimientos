using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;

public interface IObtenerOpcionesRecetaDA
{
    Task<List<OpcionRecetaDto>> ObtenerPlatosAsync();
    Task<List<OpcionRecetaDto>> ObtenerIngredientesAsync();
}
