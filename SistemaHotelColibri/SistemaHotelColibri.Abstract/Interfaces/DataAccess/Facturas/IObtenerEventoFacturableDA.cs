using SistemaHotelColibri.Abstract.Modelos.Facturas;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Facturas;

public interface IObtenerEventoFacturableDA
{
    Task<List<EventoFacturableDto>> ListarAsync(string? busqueda);
    Task<EventoFacturableDto?> ObtenerAsync(int idEvento);
}
