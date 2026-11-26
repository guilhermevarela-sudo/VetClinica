using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetClinica.Data;
using VetClinica.Models;

namespace VetClinica.Controllers;

public class AnimaisController : Controller
{
    private readonly DadosService _dados;
    public AnimaisController(DadosService dados) => _dados = dados;

    // Lista suspensa de tutores
    private void CarregarTutores(int? selecionado = null) =>
        ViewBag.Tutores = new SelectList(_dados.Tutores, "Id", "Nome", selecionado);

    public IActionResult Index()
    {
        _dados.Animais.ForEach(a => _dados.ComTutor(a));
        return View(_dados.Animais);
    }

    public IActionResult Details(int id)
    {
        var animal = _dados.Animais.FirstOrDefault(a => a.Id == id);
        if (animal == null) return NotFound();
        return View(_dados.ComTutor(animal));
    }

    public IActionResult Create()
    {
        CarregarTutores();
        return View(new Animal());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Animal animal)
    {
        if (!ModelState.IsValid)
        {
            CarregarTutores(animal.TutorId);
            return View(animal);
        }
        _dados.AddAnimal(animal);
        TempData["Sucesso"] = "Animal cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var animal = _dados.Animais.FirstOrDefault(a => a.Id == id);
        if (animal == null) return NotFound();
        CarregarTutores(animal.TutorId);
        return View(animal);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Animal animal)
    {
        if (id != animal.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            CarregarTutores(animal.TutorId);
            return View(animal);
        }

        var existente = _dados.Animais.FirstOrDefault(a => a.Id == id);
        if (existente == null) return NotFound();
        existente.Nome = animal.Nome;
        existente.Especie = animal.Especie;
        existente.Raca = animal.Raca;
        existente.Idade = animal.Idade;
        existente.TutorId = animal.TutorId;

        TempData["Sucesso"] = "Animal atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var animal = _dados.Animais.FirstOrDefault(a => a.Id == id);
        if (animal == null) return NotFound();
        return View(_dados.ComTutor(animal));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var animal = _dados.Animais.FirstOrDefault(a => a.Id == id);
        if (animal == null) return NotFound();
        _dados.Animais.Remove(animal);
        TempData["Sucesso"] = "Animal excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }
}
