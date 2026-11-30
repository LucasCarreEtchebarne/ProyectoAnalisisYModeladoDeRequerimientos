namespace SistemaHotelColibri.Abstract.Modelos.Menus;

public class RecetaDto
{
    public int IdProductoMenu { get; set; }
    public List<IngredienteRecetaDto> Ingredientes { get; set; } = [];
}

public class IngredienteRecetaDto
{
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal CantidadUtilizada { get; set; }
}

public class OpcionRecetaDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = string.Empty;
    public string Unidad { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}
