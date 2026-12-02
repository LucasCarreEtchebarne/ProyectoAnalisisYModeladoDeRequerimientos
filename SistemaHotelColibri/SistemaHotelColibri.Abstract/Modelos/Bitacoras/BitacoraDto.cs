namespace SistemaHotelColibri.Abstract.Modelos.Bitacoras;

public class BitacoraDto
{
    public long IdBitacora { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public int? IdRegistro { get; set; }
    public string AccionRealizada { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string? Descripcion { get; set; }
    public string? DetalleCambios { get; set; }
}
