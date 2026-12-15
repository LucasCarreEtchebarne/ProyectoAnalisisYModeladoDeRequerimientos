using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reservas;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Reservas;

namespace SistemaHotelColibri.BusinessLogic.Reservas;

public class CheckOutAutomaticoReservaBL : ICheckOutAutomaticoReservaBL
{
    private readonly ICheckOutAutomaticoReservaDA _checkOutAutomaticoDA;

    public CheckOutAutomaticoReservaBL(ICheckOutAutomaticoReservaDA checkOutAutomaticoDA)
    {
        _checkOutAutomaticoDA = checkOutAutomaticoDA;
    }

    public Task<int> EjecutarAsync() => _checkOutAutomaticoDA.CheckOutVencidasAsync(HoraCostaRica.Hoy);
}
