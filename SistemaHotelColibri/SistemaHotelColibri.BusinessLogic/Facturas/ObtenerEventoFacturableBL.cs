using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Facturas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Facturas;
using SistemaHotelColibri.Abstract.Modelos.Facturas;

namespace SistemaHotelColibri.BusinessLogic.Facturas;

public class ObtenerEventoFacturableBL : IObtenerEventoFacturableBL
{
    private readonly IObtenerEventoFacturableDA _obtenerDA;

    public ObtenerEventoFacturableBL(IObtenerEventoFacturableDA obtenerDA)
    {
        _obtenerDA = obtenerDA;
    }

    public Task<List<EventoFacturableDto>> ListarAsync(string? busqueda) =>
        _obtenerDA.ListarAsync(string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim());
}
