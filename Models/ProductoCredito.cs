namespace ExamenSimulador.Models;

public class ProductoCredito {
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Tea { get; set; }
    public decimal ComisionPct { get; set; }
    public int MinMeses { get; set; }
    public int MaxMeses { get; set; }
}