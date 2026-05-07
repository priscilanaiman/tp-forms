using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using top_forms.Models;

namespace top_forms.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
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
    public IActionResult GuardarDatos(string nombre, int edad, int dni, string tabajas, string empleo, int ingreso, string deudas, bool Tarjeta_de_crédito, bool Préstamo_bancario, bool Préstamo_informal, int monto, string plazo, bool terminos)
    {
        if(edad < 18 || trabajas == "no" || ingreso < 250.000 || monto <= ingreso * 5 || deudas = "si" || !terminos)
        {
            ViewBag.apto = "no";
        }
        else
        {
            ViewBag.apto = "si";
        }
        return view(Devolucion)
    }
}
