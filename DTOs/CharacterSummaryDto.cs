namespace crews_backend.DTOs;

public record CharacterSummaryDto
{
    public int Id {get; set;} 
    public string UnitType {get; set;} = string.Empty;
    public string Name {get; set;} = string.Empty;
    public string ImageUrl {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public List<string> Type {get; set;} = [];
    public List<string> Classes {get; set;} = [];
    public string Stars {get; set;} = string.Empty;
    public int Cost {get; set;}

    public int MaxHP {get; set;}
    public int MaxATK {get; set;}
    public int MaxRCV {get; set;}

    public FamilyDto Family {get; set;} = new();
    public TagsDto Tags {get; set;} = new();

    public EvolutionDto? Evolution {get; set;} 

}

public record FamilyDto
{
    public List<string> Form1 {get; set;} = [];
    public List<string>? Form2 {get; set;}
}

public record TagsDto
{
    public List<string> Form1 {get; set;} = [];
    public List<string>? Form2 {get; set;}
}

public record EvolutionDto
{
    public int? PreEvolutionId {get; set;}
    public int? SuperEvolutionId {get; set;}
}
