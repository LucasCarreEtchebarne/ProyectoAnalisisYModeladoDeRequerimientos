using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.BusinessLogic.Menus;

public class ObtenerRecetaBL : IObtenerRecetaBL
{
    private readonly IObtenerRecetaDA _obtenerDA;

    public ObtenerRecetaBL(IObtenerRecetaDA obtenerDA)
    {
        _obtenerDA = obtenerDA;
    }

    public Task<RecetaDto> ObtenerAsync(int idProductoMenu) => _obtenerDA.ObtenerAsync(idProductoMenu);
}
