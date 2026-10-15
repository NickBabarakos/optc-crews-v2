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

public enum ShopEntryType
{
    Unit,
    Skull,
    Item,
    Chest
}


public class ShopEntry
{
    public int Id {get; set;}
    public Shop Shop {get; set;}
    public Currency Currency {get; set;}
    public int Price {get; set;}

    public int Quantity{get; set;} = 1;
    public int? PurchaseLimit {get; set;}
    public bool IsLimited {get; set;} = false;

    public ShopEntryType EntryType {get; set;}

    public int? CharacterId {get; set;}
    public Character? Character {get; set;}

    public int? ItemId {get; set;}
    public GameItem? Item {get; set;}

}