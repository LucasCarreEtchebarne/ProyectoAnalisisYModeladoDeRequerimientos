using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.DataAccess.Entidades;

namespace SistemaHotelColibri.DataAccess.ConsultasIa;

public static class ConsultaIaMapeo
{
    public static ConsultaIa AEntidad(this ConsultaIaDto dto) => new()
    {
        IdUsuario = dto.IdUsuario,
        ConsultaIngresada = dto.ConsultaIngresada,
        RespuestaGenerada = dto.RespuestaGenerada,
        FechaRealizada = dto.FechaRealizada
    };

    public static ConsultaIaDto ADto(this ConsultaIa entidad, string nombreUsuario) => new()
    {
        IdConsultaIa = entidad.IdConsultaIa,
        IdUsuario = entidad.IdUsuario,
        NombreUsuario = nombreUsuario,
        ConsultaIngresada = entidad.ConsultaIngresada,
        RespuestaGenerada = entidad.RespuestaGenerada,
        FechaRealizada = entidad.FechaRealizada
    };
}
