using SistemaHotelColibri.Abstract.Modelos.Bitacoras;
using SistemaHotelColibri.DataAccess.Entidades;

namespace SistemaHotelColibri.DataAccess.Bitacoras;

public static class BitacoraMapeo
{
    public static Bitacora AEntidad(this BitacoraDto dto) => new()
    {
        IdUsuario = dto.IdUsuario,
        Modulo = dto.Modulo,
        IdRegistro = dto.IdRegistro,
        AccionRealizada = dto.AccionRealizada,
        FechaHora = dto.FechaHora,
        Descripcion = dto.Descripcion
    };

    public static BitacoraDto ADto(this Bitacora entidad, string nombreUsuario)
    {
        var lineas = (entidad.Descripcion ?? string.Empty).Split('\n', 2, StringSplitOptions.TrimEntries);

        return new BitacoraDto
        {
            IdBitacora = entidad.IdBitacora,
            IdUsuario = entidad.IdUsuario,
            NombreUsuario = nombreUsuario,
            Modulo = entidad.Modulo,
            IdRegistro = entidad.IdRegistro,
            AccionRealizada = entidad.AccionRealizada,
            FechaHora = entidad.FechaHora,
            Descripcion = string.IsNullOrWhiteSpace(lineas[0]) ? null : lineas[0],
            DetalleCambios = lineas.Length > 1 && !string.IsNullOrWhiteSpace(lineas[1]) ? lineas[1] : null
        };
    }
}
