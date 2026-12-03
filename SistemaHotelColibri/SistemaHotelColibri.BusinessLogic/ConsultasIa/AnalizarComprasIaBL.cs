using System.Text;
using SistemaHotelColibri.Abstract.Comun;
using SistemaHotelColibri.Abstract.Interfaces.BusinessLogic.ConsultasIa;
using SistemaHotelColibri.Abstract.Interfaces.DataAccess.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.ConsultasIa;
using SistemaHotelColibri.Abstract.Modelos.Reportes;

namespace SistemaHotelColibri.BusinessLogic.ConsultasIa;

public class AnalizarComprasIaBL : IAnalizarComprasIaBL
{
    private const int ProductosSuficientes = 10;

    private const string Instrucciones = ReglasConsultaIa.InstruccionesBase + """

        Tarea: recomendar las compras de inventario del hotel a partir de las existencias y del consumo registrado en el período indicado.
        El sistema ya calculó el consumo diario (salidas del período entre sus días), los días de cobertura, los días que faltan para llegar al stock mínimo, la prioridad y la cantidad sugerida de compra. Use esas cifras tal cual, sin recalcularlas.
        Escriba estas secciones, en este orden:
        Resumen: dos o tres oraciones con cuántos productos hay que comprar ya, cuántos pronto y el estado general del inventario.
        Compras urgentes: una viñeta por producto con prioridad Urgente o Pronto, con la cantidad sugerida, la unidad y el proveedor. Si son muchos, agrúpelos por proveedor.
        Hallazgos: de 2 a 4 viñetas sobre consumo, productos sin movimiento, platos del menú que dependen de productos escasos y productos sin proveedor.
        Recomendaciones: de 3 a 5 viñetas con acciones concretas (pedidos por proveedor, ajustes del stock mínimo, platos que conviene vigilar), cada una ligada a un hallazgo.

        Si un producto no tuvo consumo en el período, no suponga que no se usa: dígalo como un dato a verificar.
        """;

    private readonly IObtenerRecomendacionesCompraBL _recomendacionesBL;
    private readonly IGenerarRespuestaIaDA _generarDA;
    private readonly IRegistrarConsultaIaDA _registrarDA;

    public AnalizarComprasIaBL(
        IObtenerRecomendacionesCompraBL recomendacionesBL,
        IGenerarRespuestaIaDA generarDA,
        IRegistrarConsultaIaDA registrarDA)
    {
        _recomendacionesBL = recomendacionesBL;
        _generarDA = generarDA;
        _registrarDA = registrarDA;
    }

    public async Task<AnalisisComprasIaDto> AnalizarAsync(FiltroReporte filtro, int idUsuario)
    {
        var recomendaciones = await _recomendacionesBL.ObtenerAsync(filtro);

        var analisis = new AnalisisComprasIaDto
        {
            Recomendaciones = recomendaciones,
            Descripcion = string.Format(Mensajes.IaDescripcionCompras, Formato.Fecha(recomendaciones.Desde),
                Formato.Fecha(recomendaciones.Hasta), recomendaciones.Area ?? "todas")
        };

        if (recomendaciones.TotalProductos == 0)
        {
            analisis.Mensaje = Mensajes.IaSinProductos;
            return analisis;
        }

        return await ReglasConsultaIa.EjecutarAsync(_generarDA, _registrarDA, analisis, idUsuario, Instrucciones, Datos(recomendaciones));
    }

    private static string Datos(RecomendacionesCompraDto datos)
    {
        var texto = new StringBuilder()
            .Linea($"Fecha de hoy: {Formato.Fecha(HoraCostaRica.Hoy)}")
            .Linea($"Período de consumo: {Formato.Fecha(datos.Desde)} al {Formato.Fecha(datos.Hasta)} ({datos.Dias} días)")
            .Linea($"Área: {datos.Area ?? "todas"}")
            .Linea(string.Empty)
            .Linea("Reglas del cálculo:")
            .Linea("- Urgente: el stock está en el mínimo o por debajo.")
            .Linea($"- Pronto: con el consumo actual llega al mínimo en {RecomendacionesCompraDto.DiasAviso} días o menos.")
            .Linea($"- Stock objetivo: el mínimo más {RecomendacionesCompraDto.DiasReposicion} días de consumo; sin consumo registrado, el doble del mínimo.")
            .Linea("- Compra sugerida = stock objetivo menos stock actual, redondeada hacia arriba. Ya está calculada; no la cambie.")
            .Linea(string.Empty)
            .Linea("Resumen:")
            .Linea($"- Productos activos: {datos.TotalProductos}")
            .Linea($"- Urgentes: {datos.Urgentes}")
            .Linea($"- Pronto: {datos.Pronto}")
            .Linea($"- Productos sin consumo en el período: {datos.Productos.Count(p => p.Salidas == 0)}")
            .Linea($"- Productos sin proveedor: {datos.Productos.Count(p => p.Proveedor == null)}");

        var porComprar = datos.Productos.Where(p => p.Prioridad != RecomendacionCompraDto.PrioridadSuficiente).ToList();
        texto.Linea(string.Empty).Linea("Productos por comprar:");
        if (porComprar.Count == 0)
        {
            texto.Linea("- Ninguno");
        }

        foreach (var producto in porComprar)
        {
            Producto(texto, producto);
        }

        var suficientes = datos.Productos.Where(p => p.Prioridad == RecomendacionCompraDto.PrioridadSuficiente).ToList();
        if (suficientes.Count > 0)
        {
            texto.Linea(string.Empty).Linea($"Productos con stock suficiente (los {Math.Min(ProductosSuficientes, suficientes.Count)} más cercanos al mínimo de {suficientes.Count}):");
            foreach (var producto in suficientes.Take(ProductosSuficientes))
            {
                Producto(texto, producto);
            }
        }

        texto.Linea(string.Empty).Linea("Compra sugerida por proveedor:");
        foreach (var proveedor in porComprar.Where(p => p.CompraSugerida > 0).GroupBy(p => p.Proveedor ?? "Sin proveedor asignado"))
        {
            texto.Linea($"- {proveedor.Key}: {string.Join(", ", proveedor.Select(p => $"{Formato.Cantidad(p.CompraSugerida)} {p.UnidadMedida} de {p.Producto}"))}");
        }

        return texto.ToString();
    }

    private static void Producto(StringBuilder texto, RecomendacionCompraDto p)
    {
        var consumo = p.Salidas == 0
            ? "sin consumo en el período"
            : $"consumo {Formato.Cantidad(p.ConsumoDiario)} {p.UnidadMedida} por día, cobertura {p.DiasCobertura:0.0} días, {p.DiasHastaMinimo:0.0} días para llegar al mínimo";
        var platos = p.Platos.Count == 0 ? string.Empty : $"; se usa en: {string.Join(", ", p.Platos)}";

        texto.Linea($"- {p.Producto} ({p.Categoria}, {p.Area}; proveedor: {p.Proveedor ?? "sin asignar"}): prioridad {p.Prioridad}, stock {Formato.Cantidad(p.Stock)} {p.UnidadMedida}, mínimo {Formato.Cantidad(p.StockMinimo)}, entradas {Formato.Cantidad(p.Entradas)}, salidas {Formato.Cantidad(p.Salidas)}, {consumo}, compra sugerida {Formato.Cantidad(p.CompraSugerida)} {p.UnidadMedida}{platos}");
    }
}
