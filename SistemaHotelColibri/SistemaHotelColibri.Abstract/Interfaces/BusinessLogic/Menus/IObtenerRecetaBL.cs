using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;

public interface IObtenerRecetaBL
{
    Task<RecetaDto> ObtenerAsync(int idProductoMenu);
}
