namespace SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;

public interface IRegistrarBitacoraBL
{
    Task RegistrarAsync(int idUsuario, string modulo, string accion,
        int? idRegistro = null, string? descripcion = null, string? detalleCambios = null);
}
