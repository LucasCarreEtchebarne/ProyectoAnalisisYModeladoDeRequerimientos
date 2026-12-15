using SistemaHotelColibri.Abstract.Modelos.Menus;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Menus;

public interface IGuardarRecetaDA
{
    Task GuardarAsync(RecetaDto receta);
}
