using Microsoft.AspNetCore.Mvc;
using VetClinica.Data;

namespace VetClinica.Controllers;

public class HomeController : Controller
{
    private readonly DadosService _dados;
    public HomeController(DadosService dados) => _dados = dados;

    public IActionResult Index()
    {
        ViewBag.TotalTutores = _dados.Tutores.Count;
        ViewBag.TotalAnimais = _dados.Animais.Count;
        return View();
    }
}
