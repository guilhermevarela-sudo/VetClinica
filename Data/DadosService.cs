using VetClinica.Models;

namespace VetClinica.Data;

// Armazenamento em memória (listas). Os dados se perdem ao reiniciar.
public class DadosService
{
    public List<Tutor> Tutores { get; } = new();
    public List<Animal> Animais { get; } = new();

    private int _proxTutor = 1;
    private int _proxAnimal = 1;

    public DadosService()
    {
        var t1 = AddTutor(new Tutor { Nome = "Maria Silva", Telefone = "49 99999-1111", Email = "maria@email.com" });
        var t2 = AddTutor(new Tutor { Nome = "João Souza", Telefone = "49 98888-2222", Email = "joao@email.com" });
        AddAnimal(new Animal { Nome = "Rex", Especie = "Cachorro", Raca = "Labrador", Idade = 4, TutorId = t1.Id });
        AddAnimal(new Animal { Nome = "Mimi", Especie = "Gato", Raca = "Siamês", Idade = 2, TutorId = t2.Id });
    }

    public Tutor AddTutor(Tutor t) { t.Id = _proxTutor++; Tutores.Add(t); return t; }
    public Animal AddAnimal(Animal a) { a.Id = _proxAnimal++; Animais.Add(a); return a; }

    // Preenche a navegação Animal -> Tutor
    public Animal ComTutor(Animal a)
    {
        a.Tutor = Tutores.FirstOrDefault(t => t.Id == a.TutorId);
        return a;
    }
}
