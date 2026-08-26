namespace crews_backend.DTOs;
public record ShopsDetailDto
{
    public ShopDto RayleighBazaar {get; set;} = null!;
    public ShopDto KizunaShop {get; set;} = null!;
    public ShopDto TreasureBazaar {get; set;} = null!;
    public ShopDto RumbleShop {get; set;} = null!;
    public ShopDto PkaTicketExchange {get; set;} = null!;
    public ShopDto MedalExchange {get; set;} = null!;
    
}

public record ShopDto
{
    public List<ShopItemInfoDto> Units {get; set;} = null!;
    public List<ShopItemInfoDto> Skulls {get; set;} = null!;
}

public record ShopItemInfoDto
{
    public int CharId {get; set;}
    public int Price {get; set;}
    public string Currency {get; set;} = string.Empty;
    
}