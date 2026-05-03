namespace crews_backend.Models;

public enum Shop
{
    Rayleigh_Bazaar,
    Kizuna_Shop,
    Treasure_Bazaar,
    Rumble_Shop,
    PKA_Ticket_Exchange,
    Medal_Exchange

    
}

public enum Currency
{
    Training_Points,
    Kizuna_Insignia,
    Treasure_Map_Tickets,
    Rumble_Tickets,
    Adventure_Tickets,
    Medals,
    Gems
}

public enum ItemType
{
    Unit,
    Skull
}

public class ShopItem
{
    public int Id {get; set;}
    public int CharId {get; set;}                    //Foreign Key
    public Character Character {get; set;} = null!;  //Reference Navigation
    public ItemType ItemType {get; set;}
    public Shop Shop {get; set;}
    public int Price {get; set;}
    public Currency Currency {get; set;}
}