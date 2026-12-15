using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Facturas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Facturas;

namespace SistemaHotelColibri.BusinessLogic.Facturas;

public class RegistrarFacturaEventoBL : IRegistrarFacturaEventoBL
{
    private readonly IObtenerEventoFacturableDA _obtenerEventoDA;
    private readonly IRegistrarFacturaDA _registrarDA;

    public RegistrarFacturaEventoBL(IObtenerEventoFacturableDA obtenerEventoDA, IRegistrarFacturaDA registrarDA)
    {
        _obtenerEventoDA = obtenerEventoDA;
        _registrarDA = registrarDA;
    }

    public async Task<ResultadoOperacion> RegistrarAsync(int idEvento, int idUsuario)
    {
        var evento = await _obtenerEventoDA.ObtenerAsync(idEvento);
        var error = ReglasFactura.ValidarEvento(evento);
        if (error != null)
        {
            return ResultadoOperacion.Error(error);
        }

        var factura = ReglasFactura.Construir(Facturacion.Tipo.Evento, evento!.IdCliente, idUsuario,
            [ReglasFactura.DetalleEvento(evento)]);

        var idFactura = await _registrarDA.RegistrarAsync(factura);
        return ReglasFactura.Emitida(idFactura, factura.MontoTotal);
    }
}
