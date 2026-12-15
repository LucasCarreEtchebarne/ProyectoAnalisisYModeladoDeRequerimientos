using SistemaHotelColibri.ViewModels.Comun;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Bitacoras;
using SistemaHotelColibri.Abstract.Modelos.Pedidos;

namespace SistemaHotelColibri.Controllers;

public abstract class ControladorBase : Controller
{
    protected int IdUsuarioActual =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // Tarjeta de resumen que filtra el listado por el estado indicado al hacer clic.
    protected TarjetaResumenViewModel TarjetaEstado(string titulo, int valor, string icono, string color,
        string estado, string? estadoSeleccionado, string? detalle = null) =>
        TarjetaResumenViewModel.Crear(titulo, valor, icono, color,
            Url.Action("Index", new { estado }), estado == estadoSeleccionado, detalle);

    protected void MensajeExito(string mensaje) => TempData["MensajeExito"] = mensaje;

    protected void MensajeError(string mensaje) => TempData["MensajeError"] = mensaje;

    protected static string? Cambio(string campo, object? anterior, object? nuevo)
    {
        var valorAnterior = Formatear(anterior);
        var valorNuevo = Formatear(nuevo);
        return valorAnterior == valorNuevo ? null : $"{campo}: {valorAnterior} → {valorNuevo}";
    }

    protected static string? Dato(string campo, object? valor)
    {
        var texto = Formatear(valor);
        return texto == "—" ? null : $"{campo}: {texto}";
    }

    protected static string? UnirCambios(params string?[] cambios)
    {
        var lista = cambios.Where(c => c != null).ToList();
        return lista.Count == 0 ? null : string.Join('\n', lista);
    }

    private static string Formatear(object? valor) => valor switch
    {
        null => "—",
        string texto => string.IsNullOrWhiteSpace(texto) ? "—" : texto.Trim(),
        decimal monto => $"₡{monto:N2}",
        DateTime fecha => fecha.ToString("dd/MM/yyyy HH:mm"),
        DateOnly fecha => fecha.ToString("dd/MM/yyyy"),
        TimeOnly hora => hora.ToString("HH:mm"),
        bool si => si ? "Sí" : "No",
        _ => valor.ToString() ?? "—"
    };

    protected static string OrigenPedido(PedidoDto p) =>
        p.NumeroMesa != null ? $"Mesa {p.NumeroMesa}"
        : !string.IsNullOrWhiteSpace(p.NumeroHabitacion) ? $"Habitación {p.NumeroHabitacion}"
        : p.TipoPedido;

    protected static string TotalPedido(PedidoDto p) =>
        Formato.Colones(p.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario));

    protected static string? DetallePedido(PedidoDto p) => UnirCambios(
        Dato("Origen", OrigenPedido(p)),
        Dato("Cliente", p.NombreCliente),
        Dato("Observaciones", p.Observaciones),
        p.Detalles.Count == 0 ? null
            : "Productos: " + string.Join(", ", p.Detalles.Select(d => $"{d.NombreProducto} x{d.Cantidad}")),
        Dato("Total", TotalPedido(p)));

    protected static string? CambiosPedido(PedidoDto anterior, PedidoDto actual)
    {
        var lineas = new List<string?>
        {
            Cambio("Origen", OrigenPedido(anterior), OrigenPedido(actual)),
            Cambio("Cliente", anterior.NombreCliente, actual.NombreCliente),
            Cambio("Observaciones", anterior.Observaciones, actual.Observaciones)
        };
        foreach (var d in actual.Detalles)
        {
            var previo = anterior.Detalles.FirstOrDefault(a => a.IdProductoMenu == d.IdProductoMenu);
            lineas.Add(previo == null
                ? $"Producto agregado: {d.NombreProducto} x{d.Cantidad}"
                : Cambio($"Cantidad de {d.NombreProducto}", previo.Cantidad, d.Cantidad));
        }
        foreach (var a in anterior.Detalles.Where(a => actual.Detalles.All(d => d.IdProductoMenu != a.IdProductoMenu)))
        {
            lineas.Add($"Producto quitado: {a.NombreProducto} x{a.Cantidad}");
        }

        lineas.Add(Cambio("Total", TotalPedido(anterior), TotalPedido(actual)));
        return UnirCambios(lineas.ToArray());
    }

    protected async Task MostrarResultadoAsync(ResultadoOperacion resultado, IRegistrarBitacoraBL bitacoraBL,
        string modulo, string accion, int? idRegistro = null)
    {
        if (resultado.Exito)
        {
            await bitacoraBL.RegistrarAsync(IdUsuarioActual, modulo, accion, idRegistro, resultado.Mensaje);
        }

        MostrarResultado(resultado);
    }

    protected void MostrarResultado(ResultadoOperacion resultado)
    {
        if (resultado.Exito)
        {
            MensajeExito(resultado.Mensaje);
        }
        else
        {
            MensajeError(resultado.Mensaje);
        }
    }
}
