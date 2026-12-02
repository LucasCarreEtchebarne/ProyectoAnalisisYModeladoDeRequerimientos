using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Bitacoras;

namespace SistemaHotelColibri.BusinessLogic.Bitacoras;

public class RegistrarBitacoraBL : IRegistrarBitacoraBL
{
    private const int MaximoAccion = 50;
    private const int MaximoDescripcion = 500;

    private readonly IRegistrarBitacoraDA _registrarDA;

    public RegistrarBitacoraBL(IRegistrarBitacoraDA registrarDA)
    {
        _registrarDA = registrarDA;
    }

    public Task RegistrarAsync(int idUsuario, string modulo, string accion,
        int? idRegistro = null, string? descripcion = null, string? detalleCambios = null)
    {
        var descripcionNormalizada = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();

        if (!string.IsNullOrWhiteSpace(detalleCambios))
        {
            descripcionNormalizada = $"{descripcionNormalizada}\n{detalleCambios.Trim()}";
        }

        return _registrarDA.RegistrarAsync(new BitacoraDto
        {
            IdUsuario = idUsuario,
            Modulo = modulo,
            IdRegistro = idRegistro,
            AccionRealizada = accion.Length > MaximoAccion ? accion[..MaximoAccion] : accion,
            FechaHora = HoraCostaRica.Ahora,
            Descripcion = descripcionNormalizada is { Length: > MaximoDescripcion }
                ? descripcionNormalizada[..MaximoDescripcion]
                : descripcionNormalizada
        });
    }
}
