namespace crews_backend.DTOs;

public record CharacterSummaryDto
{
    public int Id {get; init;} 
    public string UnitType {get; init;} = string.Empty;
    public string Name {get; init;} = string.Empty;
    public string ImageUrl {get; init;} = string.Empty;
    public string Category {get; init;} = string.Empty;
    public List<string> Type {get; init;} = [];
    public List<string> Classes {get; init;} = [];
    public string Stars {get; init;} = string.Empty;
    public int Cost {get; init;}

    public int MaxHP {get; init;}
    public int MaxATK {get; init;}
    public int MaxRCV {get; init;}

    public List<string>? PotentialAbilities {get; init;} 
    public bool HasLimitBreakPlus {get; init;}
    public bool HasRumbleLimitBreakPlus {get; init;}

    public FamilyDto Family {get; init;} = new();
    public TagsDto Tags {get; init;} = new();
    public EvolutionDto? Evolution {get; init;}
    public IEnumerable<ShopItemDto>? UnitItems {get; init;}
    public IEnumerable<ShopItemDto>? SkullItems {get; init;}
}

public record FamilyDto
{
    public List<string> Form1 {get; init;} = [];
    public List<string>? Form2 {get; init;}
}

public record TagsDto
{
    public List<string> Form1 {get; init;} = [];
    public List<string>? Form2 {get; init;}
}

public record EvolutionDto
{
    public int? PreEvolutionId {get; init;}
    public SuperEvolutionDetailsDto? SuperEvolution {get; init; }
}

public record SuperEvolutionDetailsDto
{
    public int Id {get; init;}
    public List<string> Evolvers {get; init;} = [];
}

public record ShopItemDto
{
    public string Shop {get; init;} = string.Empty;
    public int Price {get; init;}
    public string Currency {get; init;} = string.Empty;
}