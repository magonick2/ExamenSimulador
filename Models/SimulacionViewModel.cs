using System.ComponentModel.DataAnnotations;
namespace ExamenSimulador.Models;

public class SimulacionViewModel {
    public ProductoCredito? Producto { get; set; }

    [Required(ErrorMessage = "Monto obligatorio")]
    [Range(0.01, 1000000, ErrorMessage = "Monto fuera de rango")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "Plazo obligatorio")]
    [Range(1, 600, ErrorMessage = "Plazo fuera de rango")]
    public int Meses { get; set; }

    public decimal Tem { get; set; }
    public decimal CuotaMensual { get; set; }
    public decimal Comision { get; set; }
    public decimal CostoTotal { get; set; }
}