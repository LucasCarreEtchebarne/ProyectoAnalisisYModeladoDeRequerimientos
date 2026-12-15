namespace SistemaHotelColibri.Abstract.Comun;

public class StockInsuficienteException : Exception
{
    public StockInsuficienteException(string mensaje) : base(mensaje)
    {
    }
}
