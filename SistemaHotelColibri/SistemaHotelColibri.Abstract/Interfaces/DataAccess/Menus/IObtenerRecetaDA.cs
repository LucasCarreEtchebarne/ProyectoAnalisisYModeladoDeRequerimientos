using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;

public interface IObtenerRecetaDA
{
    Task<RecetaDto> ObtenerAsync(int idProductoMenu);
}
