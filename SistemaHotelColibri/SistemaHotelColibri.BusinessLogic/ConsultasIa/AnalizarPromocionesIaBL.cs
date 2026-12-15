using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class AnalizarPromocionesIaBL : IAnalizarPromocionesIaBL
{
    private const int ProductosDestacados = 5;

    private const string Instrucciones = ReglasConsultaIa.InstruccionesBase + """

        Tarea: sugerir promociones y descuentos para el hotel y su restaurante a partir de la ocupación de las habitaciones y de las ventas del restaurante del período indicado.
        Escriba estas secciones, en este orden:
        Resumen: dos o tres oraciones con la situación de la ocupación y de las ventas, y cómo cambiaron frente al período anterior.
        Oportunidades: de 3 a 5 viñetas con los días de la semana, tipos de habitación y productos del menú con menor demanda, y los productos más vendidos que pueden atraer clientes.
        Promociones sugeridas: de 3 a 5 viñetas. Cada una indica a quién va dirigida, qué incluye, en qué días o temporada aplica, el dato que la justifica y cómo medir si funcionó.

        Puede proponer un porcentaje de descuento orientativo (por ejemplo, de 10 % a 15 %), pero no calcule precios con descuento, ingresos esperados ni otras cifras nuevas.
        Prefiera promociones que combinen hospedaje y restaurante cuando los datos lo justifiquen, y evite descuentos en lo que ya tiene alta demanda.
        Si un área no tiene datos suficientes, dígalo y limite las sugerencias a lo que se pueda afirmar.
        """;

    private readonly IObtenerReporteOcupacionBL _ocupacionBL;
    private readonly IObtenerReporteVentasBL _ventasBL;
    private readonly IGenerarRespuestaIaDA _generarDA;
    private readonly IRegistrarConsultaIaDA _registrarDA;

    public AnalizarPromocionesIaBL(
        IObtenerReporteOcupacionBL ocupacionBL,
        IObtenerReporteVentasBL ventasBL,
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA)
    {
        _ocupacionBL = ocupacionBL;
        _ventasBL = ventasBL;
        _generarDA = generarDA;
        _registrarDA = registrarDA;
    }

    public async Task<AnalisisPromocionesIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario)
    {
        var actual = await ObtenerDatosAsync(filtro.Desde, filtro.Hasta);
        var dias = actual.Ocupacion.Hasta.DayNumber - actual.Ocupacion.Desde.DayNumber + 1;
        var anterior = await ObtenerDatosAsync(actual.Ocupacion.Desde.AddDays(-dias), actual.Ocupacion.Desde.AddDays(-1));

        var analisis = new AnalisisPromocionesIaDto
        {
            Actual = actual,
            Anterior = anterior,
            Descripcion = string.Format(Mensajes.IaDescripcionPromociones,
                Formato.Fecha(actual.Ocupacion.Desde), Formato.Fecha(actual.Ocupacion.Hasta))
        };

        if (actual.Ocupacion.TotalHabitaciones == 0 && actual.Ventas.CantidadPedidos == 0)
        {
            analisis.Mensaje = Mensajes.IaSinDatosPromociones;
            return analisis;
        }

        return await ReglasConsultaIa.EjecutarAsync(_generarDA, _registrarDA, analisis, idUsuario, Instrucciones, Datos(actual, anterior, dias));
    }

    private async Task<DatosPromocionesDto> ObtenerDatosAsync(DateOnly desde, DateOnly hasta) => new()
    {
        Ocupacion = await _ocupacionBL.ObtenerAsync(new FiltroReporte { Desde = desde, Hasta = hasta }),
        Ventas = await _ventasBL.ObtenerAsync(new FiltroReporte { Desde = desde, Hasta = hasta })
    };

    private static string Datos(DatosPromocionesDto actual, DatosPromocionesDto anterior, int dias)
    {
        var ocupacion = actual.Ocupacion;
        var ventas = actual.Ventas;
        var texto = new StringBuilder()
            .Linea($"Fecha de hoy: {Formato.Fecha(HoraCostaRica.Hoy)}")
            .Linea(string.Empty)
            .Linea($"Período analizado: {Formato.Fecha(ocupacion.Desde)} al {Formato.Fecha(ocupacion.Hasta)} ({dias} días)");
        Resumen(texto, actual);

        texto.Linea(string.Empty)
            .Linea($"Período anterior, de la misma duración: {Formato.Fecha(anterior.Ocupacion.Desde)} al {Formato.Fecha(anterior.Ocupacion.Hasta)}");
        Resumen(texto, anterior);

        texto.Linea(string.Empty).Linea("Demanda por día de la semana en el período analizado (ocupación promedio y ventas promedio del restaurante por día):");
        var diasDelPeriodo = Enumerable.Range(0, dias).Select(i => ocupacion.Desde.AddDays(i)).ToList();
        foreach (var dia in diasDelPeriodo.GroupBy(d => d.DayOfWeek).OrderBy(g => ((int)g.Key + 6) % 7))
        {
            var ocupacionDia = ocupacion.PorDia.Where(d => d.Fecha.DayOfWeek == dia.Key).ToList();
            var promedioOcupacion = ocupacionDia.Count == 0 ? 0 : Math.Round(ocupacionDia.Average(d => d.PorcentajeOcupacion), 1);
            var ventasDia = ventas.PorDia.Where(v => v.Fecha.DayOfWeek == dia.Key).Sum(v => v.Monto);
            texto.Linea($"- {ReglasConsultaIa.Dia(dia.Key)}: ocupación {ReglasConsultaIa.Porcentaje(promedioOcupacion)}, ventas {Formato.Colones(Math.Round(ventasDia / dia.Count(), 2))} por día ({dia.Count()} días en el período)");
        }

        texto.Linea(string.Empty).Linea("Ocupación y tarifa por tipo de habitación en el período analizado:");
        foreach (var tipo in ocupacion.PorTipo.OrderBy(t => t.PorcentajeOcupacion))
        {
            var tarifa = tipo.NochesOcupadas == 0 ? 0 : Math.Round(tipo.Ingreso / tipo.NochesOcupadas, 2);
            texto.Linea($"- {tipo.TipoHabitacion}: {tipo.Habitaciones} habitaciones, ocupación {ReglasConsultaIa.Porcentaje(tipo.PorcentajeOcupacion)}, tarifa promedio {Formato.Colones(tarifa)} por noche ocupada");
        }

        texto.Linea(string.Empty).Linea("Ventas del restaurante por categoría en el período analizado:");
        foreach (var categoria in ventas.PorCategoria.OrderBy(c => c.Monto))
        {
            texto.Linea($"- {categoria.Nombre}: {Formato.Colones(categoria.Monto)} ({ReglasConsultaIa.Porcentaje(categoria.Porcentaje)} de las ventas), {categoria.Cantidad} productos");
        }

        texto.Linea(string.Empty).Linea("Ventas del restaurante por origen del pedido en el período analizado:");
        foreach (var origen in ventas.PorOrigen)
        {
            texto.Linea($"- {origen.Nombre}: {origen.Pedidos} pedidos, {Formato.Colones(origen.Monto)} ({ReglasConsultaIa.Porcentaje(origen.Porcentaje)} de las ventas)");
        }

        texto.Linea(string.Empty).Linea("Productos más vendidos en el período analizado:");
        foreach (var producto in ventas.Productos.Take(ProductosDestacados))
        {
            Producto(texto, producto);
        }

        if (ventas.Productos.Count > ProductosDestacados)
        {
            texto.Linea(string.Empty).Linea("Productos menos vendidos en el período analizado (entre los que tuvieron ventas):");
            foreach (var producto in ventas.Productos.Skip(ProductosDestacados).TakeLast(ProductosDestacados))
            {
                Producto(texto, producto);
            }
        }

        return texto.ToString();
    }

    private static void Resumen(StringBuilder texto, DatosPromocionesDto datos)
    {
        texto.Linea($"- Ocupación: {ReglasConsultaIa.Porcentaje(datos.Ocupacion.PorcentajeOcupacion)} ({datos.Ocupacion.NochesOcupadas} de {datos.Ocupacion.NochesDisponibles} noches, {datos.Ocupacion.TotalHabitaciones} habitaciones activas)")
            .Linea($"- Reservas: {datos.Ocupacion.CantidadReservas}")
            .Linea($"- Tarifa promedio por noche ocupada: {Formato.Colones(datos.Ocupacion.TarifaPromedio)}")
            .Linea($"- Ventas del restaurante: {Formato.Colones(datos.Ventas.Ventas)} en {datos.Ventas.CantidadPedidos} pedidos")
            .Linea($"- Ticket promedio del restaurante: {Formato.Colones(datos.Ventas.TicketPromedio)}");
    }

    private static void Producto(StringBuilder texto, VentaProductoReporteDto producto)
    {
        var precio = producto.Cantidad == 0 ? 0 : Math.Round(producto.Monto / producto.Cantidad, 2);
        texto.Linea($"- {producto.Producto} ({producto.Categoria}): {producto.Cantidad} unidades, {Formato.Colones(producto.Monto)}, precio promedio {Formato.Colones(precio)}");
    }
}
