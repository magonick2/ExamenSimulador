using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ExamenSimulador.Models;

namespace ExamenSimulador.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var productos = GetListaProductos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Simulador(int productId)
    {
        var producto = GetListaProductos().FirstOrDefault(p => p.Id == productId);
        if (producto == null) return RedirectToAction("Index");

        return View(new SimulacionViewModel { Producto = producto });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Calcular(SimulacionViewModel model, int productId)
    {
        var producto = GetListaProductos().FirstOrDefault(p => p.Id == productId);
        model.Producto = producto;

        if (producto != null && (model.Meses < producto.MinMeses || model.Meses > producto.MaxMeses))
        {
            ModelState.AddModelError("Meses", $"El plazo debe estar entre {producto.MinMeses} y {producto.MaxMeses} meses.");
        }

        if (!ModelState.IsValid) return View("Simulador", model);

        double tea = (double)producto!.Tea;
        double tem = Math.Pow(1 + tea, 1.0 / 12.0) - 1;
        model.Tem = Math.Round((decimal)tem, 6);

        double p = (double)model.Monto;
        double n = model.Meses;
        double cuota = p * (tem * Math.Pow(1 + tem, n)) / (Math.Pow(1 + tem, n) - 1);
        
        model.CuotaMensual = Math.Round((decimal)cuota, 2, MidpointRounding.AwayFromZero);
        model.Comision = Math.Round(model.Monto * producto.ComisionPct, 2, MidpointRounding.AwayFromZero);
        model.CostoTotal = Math.Round((model.CuotaMensual * (decimal)n) + model.Comision, 2, MidpointRounding.AwayFromZero);

        return View("Simulador", model);
    }

    // Método auxiliar para no repetir la lista en cada acción
    private List<ProductoCredito> GetListaProductos()
    {
        return new List<ProductoCredito> {
            new() { Id = 1, Nombre = "Crédito Clásico",   Tea = 0.1800m, ComisionPct = 0.0080m, MinMeses = 6,  MaxMeses = 60 },
            new() { Id = 2, Nombre = "Crédito Premium",   Tea = 0.1450m, ComisionPct = 0.0060m, MinMeses = 6,  MaxMeses = 60 },
            new() { Id = 3, Nombre = "Crédito Vehicular", Tea = 0.1290m, ComisionPct = 0.0050m, MinMeses = 12, MaxMeses = 72 },
            new() { Id = 4, Nombre = "Crédito Educación", Tea = 0.1650m, ComisionPct = 0.0070m, MinMeses = 6,  MaxMeses = 48 },
            new() { Id = 5, Nombre = "Crédito Rápido",    Tea = 0.2500m, ComisionPct = 0.0100m, MinMeses = 3,  MaxMeses = 24 }
        };
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}