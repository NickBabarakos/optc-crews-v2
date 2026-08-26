namespace crews_backend.Models;

public class CharacterEvolution
{
    public int PreEvolutionId {get; set;} 
    public int SuperEvolutionId {get; set;}
    public List<string> Evolvers {get; set;} = []; 

    public Character PreEvolution {get; set;} = null!;
    public Character SuperEvolution {get; set;} = null!;
}