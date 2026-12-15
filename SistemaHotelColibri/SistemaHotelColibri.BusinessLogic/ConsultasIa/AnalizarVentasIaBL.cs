using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class AnalizarVentasIaBL : IAnalizarVentasIaBL
{
    private const int ProductosMasVendidos = 15;
    private const int ProductosMenosVendidos = 5;

    private const string Instrucciones = ReglasConsultaIa.InstruccionesBase + """

        Tarea: analizar las ventas del restaurante del hotel en el período indicado. Las ventas son los pedidos ya facturados, sin servicio ni IVA y sin facturas anuladas.
        Escriba estas secciones, en este orden:
        Resumen: dos o tres oraciones con las ventas, los pedidos y el ticket promedio del período, y cómo cambiaron frente al período anterior.
        Hallazgos: de 3 a 5 viñetas sobre los productos y categorías que más y menos venden, el origen de los pedidos (mesas, servicio a la habitación, para llevar) y los días de la semana con más y menos ventas.
        Recomendaciones: de 3 a 5 viñetas con acciones concretas para el restaurante (menú, precios, combos, promociones, compras, personal), cada una ligada a un hallazgo.

        Si el período no tiene ventas, dígalo en el resumen y limite las recomendaciones a lo que se pueda afirmar.
        """;

    private readonly IObtenerReporteVentasBL _ventasBL;
    private readonly IGenerarRespuestaIaDA _generarDA;
    private readonly IRegistrarConsultaIaDA _registrarDA;

    public AnalizarVentasIaBL(
        IObtenerReporteVentasBL ventasBL,
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA)
    {
        _ventasBL = ventasBL;
        _generarDA = generarDA;
        _registrarDA = registrarDA;
    }

    public async Task<AnalisisVentasIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario)
    {
        var actual = await _ventasBL.ObtenerAsync(filtro);
        var dias = actual.Hasta.DayNumber - actual.Desde.DayNumber + 1;
        var anterior = await _ventasBL.ObtenerAsync(new FiltroReporte
        {
            Desde = actual.Desde.AddDays(-dias),
            Hasta = actual.Desde.AddDays(-1)
        });

        var analisis = new AnalisisVentasIaDto
        {
            Actual = actual,
            Anterior = anterior,
            Descripcion = string.Format(Mensajes.IaDescripcionVentas, Formato.Fecha(actual.Desde), Formato.Fecha(actual.Hasta))
        };

        if (actual.CantidadPedidos == 0 && anterior.CantidadPedidos == 0)
        {
            analisis.Mensaje = Mensajes.IaSinVentas;
            return analisis;
        }

        var datos = Datos(actual, anterior, dias);
        return await ReglasConsultaIa.EjecutarAsync(_generarDA, _registrarDA, analisis, idUsuario, Instrucciones, datos);
    }

    private static string Datos(ReporteVentasDto actual, ReporteVentasDto anterior, int dias)
    {
        var texto = new StringBuilder()
            .Linea($"Fecha de hoy: {Formato.Fecha(HoraCostaRica.Hoy)}")
            .Linea(string.Empty)
            .Linea($"Período analizado: {Formato.Fecha(actual.Desde)} al {Formato.Fecha(actual.Hasta)} ({dias} días)");
        Resumen(texto, actual);

        texto.Linea(string.Empty)
            .Linea($"Período anterior, de la misma duración: {Formato.Fecha(anterior.Desde)} al {Formato.Fecha(anterior.Hasta)}");
        Resumen(texto, anterior);

        Grupos(texto, "Ventas por categoría del menú en el período analizado:", actual.PorCategoria);
        Grupos(texto, "Ventas por origen del pedido en el período analizado:", actual.PorOrigen);

        texto.Linea(string.Empty).Linea("Ventas por día de la semana en el período analizado:");
        var diasDelPeriodo = Enumerable.Range(0, dias).Select(i => actual.Desde.AddDays(i)).ToList();
        foreach (var dia in diasDelPeriodo.GroupBy(d => d.DayOfWeek).OrderBy(g => ((int)g.Key + 6) % 7))
        {
            var ventasDia = actual.PorDia.Where(v => v.Fecha.DayOfWeek == dia.Key).ToList();
            var monto = ventasDia.Sum(v => v.Monto);
            texto.Linea($"- {ReglasConsultaIa.Dia(dia.Key)}: {ventasDia.Sum(v => v.Pedidos)} pedidos, {Formato.Colones(monto)} en total, promedio {Formato.Colones(Math.Round(monto / dia.Count(), 2))} por día ({dia.Count()} días en el período)");
        }

        var productos = actual.Productos;
        texto.Linea(string.Empty).Linea($"Productos más vendidos en el período analizado (de {productos.Count} productos con ventas):");
        foreach (var producto in productos.Take(ProductosMasVendidos))
        {
            Producto(texto, producto);
        }

        if (productos.Count > ProductosMasVendidos)
        {
            texto.Linea(string.Empty).Linea("Productos con menos ventas en el período analizado:");
            foreach (var producto in productos.Skip(ProductosMasVendidos).TakeLast(ProductosMenosVendidos))
            {
                Producto(texto, producto);
            }
        }

        return texto.ToString();
    }

    private static void Resumen(StringBuilder texto, ReporteVentasDto reporte)
    {
        texto.Linea($"- Ventas: {Formato.Colones(reporte.Ventas)}")
            .Linea($"- Pedidos facturados: {reporte.CantidadPedidos}")
            .Linea($"- Productos vendidos: {reporte.ProductosVendidos}")
            .Linea($"- Ticket promedio por pedido: {Formato.Colones(reporte.TicketPromedio)}")
            .Linea($"- Servicio (10 %) cobrado: {Formato.Colones(reporte.Servicio)}");
    }

    private static void Grupos(StringBuilder texto, string titulo, List<VentaGrupoReporteDto> grupos)
    {
        texto.Linea(string.Empty).Linea(titulo);
        foreach (var grupo in grupos)
        {
            texto.Linea($"- {grupo.Nombre}: {Formato.Colones(grupo.Monto)} ({ReglasConsultaIa.Porcentaje(grupo.Porcentaje)} de las ventas), {grupo.Pedidos} pedidos, {grupo.Cantidad} productos");
        }
    }

    private static void Producto(StringBuilder texto, VentaProductoReporteDto producto) =>
        texto.Linea($"- {producto.Producto} ({producto.Categoria}): {producto.Cantidad} unidades, {Formato.Colones(producto.Monto)} ({ReglasConsultaIa.Porcentaje(producto.Porcentaje)} de las ventas)");
}
