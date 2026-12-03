using System.Globalization;
using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

internal static class ReglasConsultaIa
{
    public const string InstruccionesBase = """
        Usted es el asistente de análisis del Hotel El Colibrí, un hotel con restaurante en Costa Rica.
        Le escribe al administrador del hotel, en español de Costa Rica, con trato de usted y tono profesional y directo.

        Reglas sobre los datos:
        - Use únicamente los datos que vienen en el mensaje. No invente cifras, fechas, nombres ni causas que los datos no muestren.
        - Las cifras ya están calculadas por el sistema: cítelas tal como vienen, con el mismo formato. No haga cálculos nuevos, salvo comparar dos valores que ya están en los datos.
        - Si una conclusión es una suposición, dígalo ("posiblemente", "podría deberse a").
        - Si hay pocos datos para concluir algo, dígalo en lugar de forzar una conclusión.

        Formato de la respuesta:
        - Texto plano, sin Markdown: no use #, **, tablas ni bloques de código.
        - Cada sección empieza con su título en una línea propia terminada en dos puntos.
        - Las listas usan viñetas que empiezan con "- ".
        - Máximo unas 350 palabras.
        """;

    private static readonly CultureInfo Cultura = CulturaSistema.Crear();

    private static readonly string[] NombresDias = ["domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado"];

    public static string Porcentaje(decimal valor) => valor.ToString("0.0", Cultura) + " %";

    public static string Dia(DayOfWeek dia) => NombresDias[(int)dia];

    public static StringBuilder Linea(this StringBuilder texto, string linea) => texto.Append(linea).Append('\n');

    public static async Task<T> EjecutarAsync<T>(
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA,
        T analisis,
        int idUsuario,
        string instrucciones,
        string datos) where T : AnalisisIaDto
    {
        var respuesta = await generarDA.GenerarAsync(instrucciones, datos);
        if (!respuesta.Exito)
        {
            analisis.Exito = false;
            analisis.Mensaje = respuesta.MensajeError;
            return analisis;
        }

        var fecha = HoraCostaRica.Ahora;
        analisis.IdConsultaIa = await registrarDA.RegistrarAsync(new ConsultaIaDto
        {
            IdUsuario = idUsuario,
            ConsultaIngresada = analisis.Consulta ?? analisis.Descripcion,
            RespuestaGenerada = respuesta.Texto,
            FechaRealizada = fecha
        });

        analisis.Exito = true;
        analisis.Mensaje = Mensajes.IaAnalisisGenerado;
        analisis.Analisis = respuesta.Texto;
        analisis.FechaRealizada = fecha;
        return analisis;
    }
}
