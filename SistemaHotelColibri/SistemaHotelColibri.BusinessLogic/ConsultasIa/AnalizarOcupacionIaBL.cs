using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.Reportes;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class AnalizarOcupacionIaBL : IAnalizarOcupacionIaBL
{
    private const string Instrucciones = ReglasConsultaIa.InstruccionesBase + """

        Tarea: analizar la ocupación de las habitaciones del hotel en el período indicado.
        Escriba estas secciones, en este orden:
        Resumen: dos o tres oraciones con la ocupación del período y cómo cambió frente al período anterior.
        Hallazgos: de 3 a 5 viñetas sobre los tipos de habitación, las habitaciones con ocupación más alta y más baja, y los días de la semana con más y menos demanda.
        Recomendaciones: de 3 a 5 viñetas con acciones concretas para el hotel (tarifas, promociones, mantenimiento, personal), cada una ligada a un hallazgo.

        Tenga en cuenta la fecha de hoy: las noches posteriores a hoy corresponden a reservas futuras, no a estadías ya realizadas.
        Si el período no tiene reservas, dígalo en el resumen y limite las recomendaciones a lo que se pueda afirmar.
        """;

    private readonly IObtenerReporteOcupacionBL _ocupacionBL;
    private readonly IGenerarRespuestaIaDA _generarDA;
    private readonly IRegistrarConsultaIaDA _registrarDA;

    public AnalizarOcupacionIaBL(
        IObtenerReporteOcupacionBL ocupacionBL,
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA)
    {
        _ocupacionBL = ocupacionBL;
        _generarDA = generarDA;
        _registrarDA = registrarDA;
    }

    public async Task<AnalisisOcupacionIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario)
    {
        var actual = await _ocupacionBL.ObtenerAsync(filtro);
        var anterior = await _ocupacionBL.ObtenerAsync(new FiltroReporte
        {
            Desde = actual.Desde.AddDays(-actual.Dias),
            Hasta = actual.Desde.AddDays(-1),
            TipoHabitacion = filtro.TipoHabitacion
        });

        var analisis = new AnalisisOcupacionIaDto
        {
            Actual = actual,
            Anterior = anterior,
            Descripcion = string.Format(Mensajes.IaDescripcionOcupacion,
                Formato.Fecha(actual.Desde), Formato.Fecha(actual.Hasta), filtro.TipoHabitacion ?? "Todos")
        };

        if (actual.TotalHabitaciones == 0)
        {
            analisis.Mensaje = Mensajes.IaSinHabitaciones;
            return analisis;
        }

        var datos = Datos(actual, anterior, filtro.TipoHabitacion);
        return await ReglasConsultaIa.EjecutarAsync(_generarDA, _registrarDA, analisis, idUsuario, Instrucciones, datos);
    }

    private static string Datos(ReporteOcupacionDto actual, ReporteOcupacionDto anterior, string? tipoHabitacion)
    {
        var texto = new StringBuilder()
            .Linea($"Fecha de hoy: {Formato.Fecha(HoraCostaRica.Hoy)}")
            .Linea($"Tipo de habitación analizado: {tipoHabitacion ?? "todos"}")
            .Linea(string.Empty)
            .Linea($"Período analizado: {Formato.Fecha(actual.Desde)} al {Formato.Fecha(actual.Hasta)} ({actual.Dias} días)");
        Resumen(texto, actual);

        texto.Linea(string.Empty)
            .Linea($"Período anterior, de la misma duración: {Formato.Fecha(anterior.Desde)} al {Formato.Fecha(anterior.Hasta)}");
        Resumen(texto, anterior);

        texto.Linea(string.Empty).Linea("Ocupación por tipo de habitación en el período analizado:");
        foreach (var tipo in actual.PorTipo)
        {
            texto.Linea($"- {tipo.TipoHabitacion}: {tipo.Habitaciones} habitaciones, {tipo.NochesOcupadas} de {tipo.NochesDisponibles} noches ocupadas ({ReglasConsultaIa.Porcentaje(tipo.PorcentajeOcupacion)}), ingreso {Formato.Colones(tipo.Ingreso)}");
        }

        texto.Linea(string.Empty).Linea("Ocupación promedio por día de la semana en el período analizado:");
        var porDiaSemana = actual.PorDia
            .GroupBy(d => d.Fecha.DayOfWeek)
            .OrderBy(g => ((int)g.Key + 6) % 7);
        foreach (var dia in porDiaSemana)
        {
            texto.Linea($"- {ReglasConsultaIa.Dia(dia.Key)}: {ReglasConsultaIa.Porcentaje(Math.Round(dia.Average(d => d.PorcentajeOcupacion), 1))} ({dia.Count()} días en el período)");
        }

        texto.Linea(string.Empty).Linea("Ocupación por habitación en el período analizado:");
        foreach (var habitacion in actual.Habitaciones.OrderByDescending(h => h.PorcentajeOcupacion))
        {
            texto.Linea($"- Habitación {habitacion.NumeroHabitacion} ({habitacion.TipoHabitacion}, estado actual {habitacion.EstadoActual}): {habitacion.NochesOcupadas} noches ocupadas ({ReglasConsultaIa.Porcentaje(habitacion.PorcentajeOcupacion)}), {habitacion.Reservas} reservas, ingreso {Formato.Colones(habitacion.Ingreso)}");
        }

        return texto.ToString();
    }

    private static void Resumen(StringBuilder texto, ReporteOcupacionDto reporte)
    {
        texto.Linea($"- Habitaciones activas: {reporte.TotalHabitaciones}")
            .Linea($"- Noches ocupadas: {reporte.NochesOcupadas} de {reporte.NochesDisponibles} disponibles")
            .Linea($"- Ocupación: {ReglasConsultaIa.Porcentaje(reporte.PorcentajeOcupacion)}")
            .Linea($"- Reservas: {reporte.CantidadReservas}")
            .Linea($"- Ingreso de hospedaje estimado: {Formato.Colones(reporte.IngresoHospedaje)}")
            .Linea($"- Tarifa promedio por noche ocupada: {Formato.Colones(reporte.TarifaPromedio)}");
    }
}
