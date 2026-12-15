using SistemaHotelColibri.Abstract.Modelos.Facturas;

namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Facturas;

public interface IObtenerEventoFacturableBL
{
    Task<List<EventoFacturableDto>> ListarAsync(string? busqueda);
}
