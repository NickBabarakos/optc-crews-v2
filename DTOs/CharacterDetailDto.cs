using crews_backend.Models.UnitStructures;

namespace crews_backend.DTOs;

public record CharacterDetailDto
{
    public int Id {get; set;}
    public Abilities? Abilities {get; set;}
    public List<ShopItemDto>? UnitItems {get; set;}
    public List<ShopItemDto>? SkullItems {get; set;}
}

public record ShopItemDto
{
    public string Shop {get; set;} = string.Empty;
    public int Price {get; set;}
    public string Currency {get; set;} = string.Empty;
}