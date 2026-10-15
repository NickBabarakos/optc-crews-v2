namespace crews_backend.DTOs;

public record ShopCatalogDto
{
    public List<CharacterShopItemDto> Copies { get; init; } = [];
    public List<SkullShopItemDto> Skulls { get; init; } = [];
    public List<GenericShopItemDto> GameItems { get; init; } = [];
    public List<ChestShopItemDto> Chests { get; init; } = [];
} 

public record ShopListingDto
{
    public int ShopEntryId {get; init;} 
    public string Shop {get; init;} = string.Empty;
    public int Price {get; init;}
    public string Currency {get; init;} = string.Empty;
    public int? Limit {get; init;}
    public int Quantity{get; init;}
    public bool IsLimited {get; init;}
}

public record CharacterShopItemDto
{
    public int CharacterId {get; init;}
    public string Name {get; init;} = string.Empty;
    public string Type {get; init;} = string.Empty;
    public string ImageUrl {get; init;} = string.Empty;
    public List<ShopListingDto> Shops {get; init;} = [];
}

public record SkullShopItemDto
{
    public int CharacterId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Type {get; init;} = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public List<ShopListingDto> Shops { get; init; } = [];
}


public record GenericShopItemDto
{
    public int ItemId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty; // Category από το Item
    public string ImageUrl { get; init; } = string.Empty;
    public List<ShopListingDto> Shops { get; init; } = [];
}

public record ChestShopItemDto
{
    public int ItemId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Type {get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public List<ChestContentDto> Contents { get; init; } = [];
    public List<ShopListingDto> Shops { get; init; } = [];
}

public record ChestContentDto
{
    public string Name { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
}