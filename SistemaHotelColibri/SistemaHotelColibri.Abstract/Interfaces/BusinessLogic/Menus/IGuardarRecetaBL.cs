using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Menus;

public interface IGuardarRecetaBL
{
    Task<ResultadoOperacion> GuardarAsync(RecetaDto receta);
}
