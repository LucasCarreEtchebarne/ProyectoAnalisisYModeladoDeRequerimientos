using Microsoft.EntityFrameworkCore;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Facturas;
using SistemaHotelColibri.Abstract.Modelos.Facturas;
using SistemaHotelColibri.DataAccess.Contexto;

namespace SistemaHotelColibri.DataAccess.Facturas;

public class ObtenerEventoFacturableDA : IObtenerEventoFacturableDA
{
    private const int MaximoResultados = 50;

    private readonly HotelColibriContext _contexto;

    public ObtenerEventoFacturableDA(HotelColibriContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<EventoFacturableDto>> ListarAsync(string? busqueda)
    {
        var consulta = Proyectar()
            .Where(e => e.EstadoEvento != Estados.Evento.Cancelado && !e.YaFacturado);

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            consulta = consulta.Where(e => e.NombreCliente.Contains(busqueda)
                                        || e.IdentificacionCliente.Contains(busqueda)
                                        || e.NombreEvento.Contains(busqueda));
        }

        return await consulta
            .OrderBy(e => e.FechaEvento)
            .ThenBy(e => e.NombreEvento)
            .Take(MaximoResultados)
            .ToListAsync();
    }

    public Task<EventoFacturableDto?> ObtenerAsync(int idEvento) =>
        Proyectar().FirstOrDefaultAsync(e => e.IdEvento == idEvento);

    private IQueryable<EventoFacturableDto> Proyectar() =>
        _contexto.Evento
            .AsNoTracking()
            .Select(e => new EventoFacturableDto
            {
                IdEvento = e.IdEvento,
                IdCliente = e.IdCliente,
                NombreCliente = (e.IdClienteNavigation.Nombre + " " + e.IdClienteNavigation.PrimerApellido + " " +
                                 (e.IdClienteNavigation.SegundoApellido ?? "")).Trim(),
                IdentificacionCliente = e.IdClienteNavigation.Identificacion,
                NombreEvento = e.NombreEvento,
                NombreEspacio = e.IdEspacioNavigation.NombreEspacio,
                FechaEvento = e.FechaEvento,
                EstadoEvento = e.EstadoEvento,
                MontoAcordado = e.MontoAcordado,
                YaFacturado = e.DetalleFactura.Any(d => d.IdFacturaNavigation.EstadoFactura != Estados.Factura.Anulada)
            });
}
