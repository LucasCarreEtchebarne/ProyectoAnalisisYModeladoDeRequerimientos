using System.Globalization;

namespace SistemaHotelColibri.Abstract.Comun;

public static class Codigos
{
    public static string Cliente(int id) => Crear("CLI", id, 4);
    public static string Habitacion(int id) => Crear("HAB", id);
    public static string Reserva(int id) => Crear("RES", id);
    public static string Pedido(int id) => Crear("PED", id);
    public static string Pago(int id) => Crear("PAG", id);
    public static string Evento(int id) => Crear("EVE", id);
    public static string Espacio(int id) => Crear("ESP", id);
    public static string Tarea(int id) => Crear("TAR", id);
    public static string Mesa(int id) => Crear("MES", id);
    public static string Menu(int id) => Crear("MEN", id);
    public static string Inventario(int id) => Crear("INV", id);
    public static string Categoria(int id) => Crear("CAT", id);
    public static string Proveedor(int id) => Crear("PRV", id);
    public static string Movimiento(int id) => Crear("MOV", id);
    public static string Bitacora(long id) => Crear("BIT", id);
    public static string ConsultaIa(int id) => Crear("IAC", id);
    public static string Usuario(int id) => Crear("USU", id);
    public static string Factura(int id) => Crear("FAC", id, 6);

    public static string Crear(string prefijo, long id, int largo = 3) =>
        $"{prefijo}-{id.ToString(CultureInfo.InvariantCulture).PadLeft(largo, '0')}";

    public static bool TryObtenerId(string? codigo, out long id)
    {
        id = 0;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return false;
        }

        var texto = codigo.Trim();
        var guion = texto.IndexOf('-');
        if (guion != 3 || !texto.AsSpan(0, 3).ToString().All(char.IsLetter))
        {
            return false;
        }

        return long.TryParse(texto.AsSpan(guion + 1), NumberStyles.None, CultureInfo.InvariantCulture, out id);
    }
}
