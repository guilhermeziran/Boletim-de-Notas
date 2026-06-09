using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BoletimDeNotas.Models;

namespace BoletimDeNotas.Controllers;

public class BoletimController : Controller
{
    private void PopulateNotas()
    {
        ViewBag.disciplina = new List<string>
        {
            "Desenvolvimento para internet",
            "Internet das Coisas",
            "Programação Front-End",
            "Projeto em Empreendedorismo"
        };

        ViewBag.nota = new List<double> { 10, 2.0, 8.0, 1.0 };
    }

    public IActionResult Index()
    {
        PopulateNotas();
        return View("Boletim");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Boletim()
    {
        PopulateNotas();
        return View();
    }
    
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

}