namespace crews_backend.DTOs;
public record ShopsDetailDto
{
    public ShopDto Rayleigh_Bazaar {get; set;} = null!;
    public ShopDto Kizuna_Shop {get; set;} = null!;
    public ShopDto Treasure_Bazaar {get; set;} = null!;
    public ShopDto Rumble_Shop {get; set;} = null!;
    public ShopDto PKA_Ticket_Exchange {get; set;} = null!;
    public ShopDto Medal_Exchange {get; set;} = null!;
    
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