using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Usuarios;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.Usuarios;
using SistemaHotelColibri.Abstract.Modelos.Usuarios;

namespace SistemaHotelColibri.BusinessLogic.Usuarios;

public class IniciarSesionBL : IIniciarSesionBL
{
    private readonly IIniciarSesionDA _iniciarSesionDA;
    private readonly IRegistrarBitacoraBL _bitacoraBL;

    public IniciarSesionBL(IIniciarSesionDA iniciarSesionDA, IRegistrarBitacoraBL bitacoraBL)
    {
        _iniciarSesionDA = iniciarSesionDA;
        _bitacoraBL = bitacoraBL;
    }

    public async Task<ResultadoInicioSesion> IniciarSesionAsync(string usuarioOCorreo, string contrasena, bool recordar)
    {
        var identificador = usuarioOCorreo.Trim();
        if (identificador.Length == 0 || string.IsNullOrEmpty(contrasena))
        {
            return ResultadoInicioSesion.CredencialesInvalidas;
        }

        var resultado = await _iniciarSesionDA.IniciarSesionAsync(identificador, contrasena, recordar);
        await RegistrarEnBitacoraAsync(identificador, resultado);
        return resultado;
    }

    // USR-005: queda en la bitácora cada inicio de sesión y cada intento fallido de un usuario que existe.
    private async Task RegistrarEnBitacoraAsync(string identificador, ResultadoInicioSesion resultado)
    {
        try
        {
            var idUsuario = await _iniciarSesionDA.ObtenerIdUsuarioAsync(identificador);
            if (idUsuario is not > 0)
            {
                return;
            }

            var (accion, descripcion) = resultado switch
            {
                ResultadoInicioSesion.Exitoso => (AccionesBitacora.IniciarSesion, "Inició sesión en el sistema."),
                ResultadoInicioSesion.DebeCambiarContrasena => (AccionesBitacora.IniciarSesion, "Inició sesión en el sistema (debe cambiar la contraseña)."),
                ResultadoInicioSesion.Bloqueado => (AccionesBitacora.InicioSesionFallido, "Intento de inicio de sesión con el usuario bloqueado."),
                ResultadoInicioSesion.Inactivo => (AccionesBitacora.InicioSesionFallido, "Intento de inicio de sesión con el usuario inactivo."),
                _ => (AccionesBitacora.InicioSesionFallido, "Intento de inicio de sesión con contraseña incorrecta.")
            };

            await _bitacoraBL.RegistrarAsync(idUsuario.Value, ModulosBitacora.Usuarios, accion, idUsuario, descripcion);
        }
        catch
        {
            // Si la bitácora falla, el inicio de sesión no se debe caer por eso.
        }
    }
}
