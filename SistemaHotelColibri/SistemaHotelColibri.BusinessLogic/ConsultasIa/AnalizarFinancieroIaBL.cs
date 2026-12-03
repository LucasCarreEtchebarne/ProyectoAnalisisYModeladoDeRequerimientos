using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Facturas;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class AnalizarFinancieroIaBL : IAnalizarFinancieroIaBL
{
    private const int FacturasPendientes = 10;
    private const int Clientes = 5;

    private const string Instrucciones = ReglasConsultaIa.InstruccionesBase + """

        Tarea: hacer un análisis financiero consolidado del hotel en el período indicado, integrando lo facturado (hospedaje, restaurante y eventos) con los pagos recibidos.
        Escriba estas secciones, en este orden:
        Resumen: dos o tres oraciones con lo facturado, lo cobrado y lo pendiente por cobrar, y cómo cambiaron frente al período anterior.
        Ingresos: de 2 a 4 viñetas sobre la composición de los ingresos por concepto y por tipo de factura, y los días con más facturación.
        Cobros y cuentas por cobrar: de 2 a 4 viñetas sobre los métodos de pago, el porcentaje cobrado, la antigüedad de los saldos pendientes y las facturas anuladas.
        Recomendaciones: de 3 a 5 viñetas con acciones concretas (seguimiento de cobros, métodos de pago, control de anulaciones, impulso de las áreas con menos ingresos), cada una ligada a un dato.

        Los pagos del período pueden corresponder a facturas emitidas antes del período; no los trate como un error.
        Si el período no tiene facturas, dígalo en el resumen y limite las recomendaciones a lo que se pueda afirmar.
        """;

    private readonly IObtenerReporteIngresosBL _ingresosBL;
    private readonly IGenerarRespuestaIaDA _generarDA;
    private readonly IRegistrarConsultaIaDA _registrarDA;

    public AnalizarFinancieroIaBL(
        IObtenerReporteIngresosBL ingresosBL,
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA)
    {
        _ingresosBL = ingresosBL;
        _generarDA = generarDA;
        _registrarDA = registrarDA;
    }

    public async Task<AnalisisFinancieroIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario)
    {
        var actual = await _ingresosBL.ObtenerAsync(filtro);
        var dias = actual.Hasta.DayNumber - actual.Desde.DayNumber + 1;
        var anterior = await _ingresosBL.ObtenerAsync(new FiltroReporte
        {
            Desde = actual.Desde.AddDays(-dias),
            Hasta = actual.Desde.AddDays(-1)
        });

        var analisis = new AnalisisFinancieroIaDto
        {
            Actual = actual,
            Anterior = anterior,
            Descripcion = string.Format(Mensajes.IaDescripcionFinanciero, Formato.Fecha(actual.Desde), Formato.Fecha(actual.Hasta))
        };

        if (actual.Facturas.Count == 0 && actual.TotalCobrado == 0 && anterior.Facturas.Count == 0 && anterior.TotalCobrado == 0)
        {
            analisis.Mensaje = Mensajes.IaSinIngresos;
            return analisis;
        }

        return await ReglasConsultaIa.EjecutarAsync(_generarDA, _registrarDA, analisis, idUsuario, Instrucciones, Datos(actual, anterior, dias));
    }

    private static decimal PorcentajeCobrado(ReporteIngresosDto reporte) =>
        reporte.TotalFacturado == 0 ? 0 : Math.Round((reporte.TotalFacturado - reporte.PendientePorCobrar) * 100 / reporte.TotalFacturado, 1);

    private static string Datos(ReporteIngresosDto actual, ReporteIngresosDto anterior, int dias)
    {
        var hoy = HoraCostaRica.Hoy;
        var texto = new StringBuilder()
            .Linea($"Fecha de hoy: {Formato.Fecha(hoy)}")
            .Linea(string.Empty)
            .Linea($"Período analizado: {Formato.Fecha(actual.Desde)} al {Formato.Fecha(actual.Hasta)} ({dias} días)");
        Resumen(texto, actual);

        texto.Linea(string.Empty)
            .Linea($"Período anterior, de la misma duración: {Formato.Fecha(anterior.Desde)} al {Formato.Fecha(anterior.Hasta)}");
        Resumen(texto, anterior);

        var vigentes = actual.Facturas.Where(f => f.EstadoFactura != Estados.Factura.Anulada).ToList();

        texto.Linea(string.Empty).Linea("Ingresos por concepto en el período analizado (subtotal sin servicio ni IVA):");
        foreach (var concepto in actual.PorConcepto)
        {
            texto.Linea($"- {concepto.Concepto}: {Formato.Colones(concepto.Monto)} ({ReglasConsultaIa.Porcentaje(concepto.Porcentaje)}), {concepto.Lineas} líneas facturadas");
        }

        texto.Linea(string.Empty).Linea("Facturas vigentes por tipo en el período analizado:");
        foreach (var tipo in vigentes.GroupBy(f => f.TipoFactura).OrderByDescending(g => g.Sum(f => f.MontoTotal)))
        {
            texto.Linea($"- {tipo.Key}: {tipo.Count()} facturas, {Formato.Colones(tipo.Sum(f => f.MontoTotal))}");
        }

        texto.Linea(string.Empty).Linea("Pagos aprobados por método en el período analizado:");
        if (actual.PorMetodoPago.Count == 0)
        {
            texto.Linea("- Sin pagos");
        }

        foreach (var metodo in actual.PorMetodoPago)
        {
            texto.Linea($"- {metodo.MetodoPago}: {metodo.Pagos} pagos, {Formato.Colones(metodo.Monto)} ({ReglasConsultaIa.Porcentaje(metodo.Porcentaje)})");
        }

        texto.Linea(string.Empty).Linea("Días con más facturación en el período analizado:");
        foreach (var dia in actual.PorDia.OrderByDescending(d => d.Facturado).Take(5))
        {
            texto.Linea($"- {ReglasConsultaIa.Dia(dia.Fecha.DayOfWeek)} {Formato.Fecha(dia.Fecha)}: facturado {Formato.Colones(dia.Facturado)}, cobrado {Formato.Colones(dia.Cobrado)}");
        }

        var pendientes = vigentes.Where(f => f.Saldo > 0).ToList();
        texto.Linea(string.Empty).Linea($"Antigüedad de los saldos pendientes de las facturas del período ({pendientes.Count} facturas con saldo):");
        foreach (var (nombre, minimo, maximo) in new[] { ("De 0 a 7 días", 0, 7), ("De 8 a 30 días", 8, 30), ("Más de 30 días", 31, int.MaxValue) })
        {
            var grupo = pendientes.Where(f => Antiguedad(f, hoy) >= minimo && Antiguedad(f, hoy) <= maximo).ToList();
            texto.Linea($"- {nombre}: {grupo.Count} facturas, {Formato.Colones(grupo.Sum(f => f.Saldo))}");
        }

        if (pendientes.Count > 0)
        {
            texto.Linea(string.Empty).Linea("Facturas con mayor saldo pendiente:");
            foreach (var factura in pendientes.OrderByDescending(f => f.Saldo).Take(FacturasPendientes))
            {
                texto.Linea($"- {factura.NumeroFactura} ({factura.TipoFactura}, {factura.ClienteMostrado}): total {Formato.Colones(factura.MontoTotal)}, pagado {Formato.Colones(factura.TotalPagado)}, saldo {Formato.Colones(factura.Saldo)}, emitida hace {Antiguedad(factura, hoy)} días");
            }
        }

        texto.Linea(string.Empty).Linea("Clientes con más facturación en el período analizado:");
        foreach (var cliente in vigentes.GroupBy(f => f.ClienteMostrado).OrderByDescending(g => g.Sum(f => f.MontoTotal)).Take(Clientes))
        {
            texto.Linea($"- {cliente.Key}: {cliente.Count()} facturas, {Formato.Colones(cliente.Sum(f => f.MontoTotal))}");
        }

        var anuladas = actual.Facturas.Where(f => f.EstadoFactura == Estados.Factura.Anulada).ToList();
        if (anuladas.Count > 0)
        {
            texto.Linea(string.Empty).Linea("Facturas anuladas en el período analizado:");
            foreach (var factura in anuladas)
            {
                texto.Linea($"- {factura.NumeroFactura} ({factura.TipoFactura}): {Formato.Colones(factura.MontoTotal)}, motivo: {factura.MotivoAnulacion}");
            }
        }

        return texto.ToString();
    }

    private static void Resumen(StringBuilder texto, ReporteIngresosDto reporte)
    {
        texto.Linea($"- Facturas emitidas vigentes: {reporte.FacturasEmitidas}")
            .Linea($"- Facturas anuladas: {reporte.FacturasAnuladas}")
            .Linea($"- Subtotal: {Formato.Colones(reporte.Subtotal)}")
            .Linea($"- Servicio (10 %): {Formato.Colones(reporte.Servicio)}")
            .Linea($"- IVA (13 %): {Formato.Colones(reporte.Iva)}")
            .Linea($"- Total facturado: {Formato.Colones(reporte.TotalFacturado)}")
            .Linea($"- Factura promedio: {Formato.Colones(reporte.FacturasEmitidas == 0 ? 0 : Math.Round(reporte.TotalFacturado / reporte.FacturasEmitidas, 2))}")
            .Linea($"- Pagos aprobados recibidos en el período: {Formato.Colones(reporte.TotalCobrado)}")
            .Linea($"- Pendiente por cobrar de las facturas del período: {Formato.Colones(reporte.PendientePorCobrar)}")
            .Linea($"- Porcentaje cobrado de lo facturado en el período: {ReglasConsultaIa.Porcentaje(PorcentajeCobrado(reporte))}");
    }

    private static int Antiguedad(FacturaDto factura, DateOnly hoy) => hoy.DayNumber - DateOnly.FromDateTime(factura.FechaEmision).DayNumber;
}
