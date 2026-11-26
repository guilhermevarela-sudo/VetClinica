using Microsoft.AspNetCore.Mvc;
using VetClinica.Data;
using VetClinica.Models;

namespace VetClinica.Controllers;

public class TutoresController : Controller
{
    private readonly DadosService _dados;
    public TutoresController(DadosService dados) => _dados = dados;

    public IActionResult Index() => View(_dados.Tutores);

    public IActionResult Details(int id)
    {
        var tutor = _dados.Tutores.FirstOrDefault(t => t.Id == id);
        if (tutor == null) return NotFound();
        tutor.Animais = _dados.Animais.Where(a => a.TutorId == id).ToList();
        return View(tutor);
    }

    public IActionResult Create() => View(new Tutor());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Tutor tutor)
    {
        if (!ModelState.IsValid) return View(tutor);
        _dados.AddTutor(tutor);
        TempData["Sucesso"] = "Tutor cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var tutor = _dados.Tutores.FirstOrDefault(t => t.Id == id);
        if (tutor == null) return NotFound();
        return View(tutor);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Tutor tutor)
    {
        if (id != tutor.Id) return NotFound();
        if (!ModelState.IsValid) return View(tutor);

        var existente = _dados.Tutores.FirstOrDefault(t => t.Id == id);
        if (existente == null) return NotFound();
        existente.Nome = tutor.Nome;
        existente.Telefone = tutor.Telefone;
        existente.Email = tutor.Email;

        TempData["Sucesso"] = "Tutor atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var tutor = _dados.Tutores.FirstOrDefault(t => t.Id == id);
        if (tutor == null) return NotFound();
        return View(tutor);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var tutor = _dados.Tutores.FirstOrDefault(t => t.Id == id);
        if (tutor == null) return NotFound();

        if (_dados.Animais.Any(a => a.TutorId == id))
        {
            TempData["Erro"] = "Não é possível excluir um tutor que possui animais cadastrados.";
            return RedirectToAction(nameof(Index));
        }

        _dados.Tutores.Remove(tutor);
        TempData["Sucesso"] = "Tutor excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }
}
