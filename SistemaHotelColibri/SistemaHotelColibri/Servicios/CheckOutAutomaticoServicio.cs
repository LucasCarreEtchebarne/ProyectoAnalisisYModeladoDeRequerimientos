using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;

namespace SistemaHotelColibri.Servicios;

public class CheckOutAutomaticoServicio : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromMinutes(15);

    private readonly IServiceScopeFactory _alcances;
    private readonly ILogger<CheckOutAutomaticoServicio> _registro;

    public CheckOutAutomaticoServicio(IServiceScopeFactory alcances, ILogger<CheckOutAutomaticoServicio> registro)
    {
        _alcances = alcances;
        _registro = registro;
    }

    protected override async Task ExecuteAsync(CancellationToken cancelacion)
    {
        using var temporizador = new PeriodicTimer(Intervalo);
        do
        {
            try
            {
                using var alcance = _alcances.CreateScope();
                var checkOutBL = alcance.ServiceProvider.GetRequiredService<ICheckOutAutomaticoReservaBL>();
                var total = await checkOutBL.EjecutarAsync();
                if (total > 0)
                {
                    _registro.LogInformation("Check-out automático aplicado a {Total} reserva(s) vencidas.", total);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _registro.LogError(ex, "No se pudo aplicar el check-out automático.");
            }
        }
        while (await temporizador.WaitForNextTickAsync(cancelacion));
    }
}
