using SistemaHotelColibri.Abstract.Modelos.Usuarios;

namespace SistemaHotelColibri.Abstract.Interfaces.DataAccess.Usuarios;

public interface IIniciarSesionDA
{
    Task<ResultadoInicioSesion> IniciarSesionAsync(string usuarioOCorreo, string contrasena, bool recordar);

    // Id del usuario con ese nombre o correo (null si no existe). Se usa para la bitácora.
    Task<int?> ObtenerIdUsuarioAsync(string usuarioOCorreo);
}
