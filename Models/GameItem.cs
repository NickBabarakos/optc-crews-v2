namespace crews_backend.Models;

public class GameItem
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public string ImageUrl {get; set;} = string.Empty;
    public List<ChestContent> Contents {get; set;} = [];

    public ICollection<ShopEntry> ShopEntries {get; set;} = [];
}

public class ChestContent
{
    public string Name {get; set;} = string.Empty;
    public int Quantity {get; set;} = 1;
    public string ImageUrl {get; set; } = string.Empty;
}