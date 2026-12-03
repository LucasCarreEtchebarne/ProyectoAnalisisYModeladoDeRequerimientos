using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;

public interface IObtenerOpcionesRecetaBL
{
    Task<List<OpcionRecetaDto>> ObtenerPlatosAsync();
    Task<List<OpcionRecetaDto>> ObtenerIngredientesAsync();
}
