using Microsoft.AspNetCore.Mvc.Filters;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;

namespace SistemaHotelColibri.Filtros;

// Antes de cualquier página se cierran las estadías vencidas (check-out automático) para que
// Inicio, Habitaciones, Pedidos, Reservas, Reportes y el Asistente IA vean el mismo estado.
// Se ejecuta como mucho una vez por minuto para no consultar la base en cada clic.
public class SincronizarEstadiasFiltro : IAsyncActionFilter
{
    private static readonly SemaphoreSlim Candado = new(1, 1);
    private static DateTime _ultimaEjecucion = DateTime.MinValue;

    private readonly ICheckOutAutomaticoReservaBL _checkOutAutomaticoBL;
    private readonly ILogger<SincronizarEstadiasFiltro> _registro;

    public SincronizarEstadiasFiltro(ICheckOutAutomaticoReservaBL checkOutAutomaticoBL, ILogger<SincronizarEstadiasFiltro> registro)
    {
        _checkOutAutomaticoBL = checkOutAutomaticoBL;
        _registro = registro;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate siguiente)
    {
        if (contexto.HttpContext.User.Identity?.IsAuthenticated == true
            && DateTime.UtcNow - _ultimaEjecucion > TimeSpan.FromMinutes(1)
            && await Candado.WaitAsync(0))
        {
            try
            {
                var cerradas = await _checkOutAutomaticoBL.EjecutarAsync();
                _ultimaEjecucion = DateTime.UtcNow;
                if (cerradas > 0)
                {
                    _registro.LogInformation("Check-out automático: {Cantidad} estadía(s) o habitación(es) actualizadas.", cerradas);
                }
            }
            catch (Exception error)
            {
                // Si falla, la página se muestra igual; se vuelve a intentar en la siguiente visita.
                _registro.LogError(error, "No se pudo ejecutar el check-out automático.");
            }
            finally
            {
                Candado.Release();
            }
        }

        await siguiente();
    }
}
