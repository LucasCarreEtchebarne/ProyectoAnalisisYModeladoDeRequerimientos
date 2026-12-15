using SistemaHotelColibri.Abstract.Comun;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Facturas;

public interface IRegistrarFacturaEventoBL
{
    Task<ResultadoOperacion> RegistrarAsync(int idEvento, int idUsuario);
}
