using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;
using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.BusinessLogic.Menus;

public class ObtenerOpcionesRecetaBL : IObtenerOpcionesRecetaBL
{
    private readonly IObtenerOpcionesRecetaDA _opcionesDA;

    public ObtenerOpcionesRecetaBL(IObtenerOpcionesRecetaDA opcionesDA)
    {
        _opcionesDA = opcionesDA;
    }

    public Task<List<OpcionRecetaDto>> ObtenerPlatosAsync() => _opcionesDA.ObtenerPlatosAsync();

    public Task<List<OpcionRecetaDto>> ObtenerIngredientesAsync() => _opcionesDA.ObtenerIngredientesAsync();
}
