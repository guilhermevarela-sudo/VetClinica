using System.ComponentModel.DataAnnotations;

namespace VetClinica.Models;

public class Animal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do animal é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "A espécie é obrigatória.")]
    [StringLength(30, ErrorMessage = "A espécie deve ter no máximo 30 caracteres.")]
    [Display(Name = "Espécie")]
    public string Especie { get; set; }

    [StringLength(50, ErrorMessage = "A raça deve ter no máximo 50 caracteres.")]
    [Display(Name = "Raça")]
    public string Raca { get; set; }

    [Range(0, 50, ErrorMessage = "A idade deve estar entre 0 e 50 anos.")]
    public int Idade { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um tutor.")]
    [Display(Name = "Tutor")]
    public int TutorId { get; set; }

    public Tutor Tutor { get; set; }
}
