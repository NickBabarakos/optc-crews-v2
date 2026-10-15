namespace crews_backend.Models;

public class Character
{
    public int Id {get; set;}        //Unit Id
    public string UnitType {get;set;} = string.Empty;    //Solo, Dual, VS
    public string Name {get; set;} = string.Empty;       //Unit Name
    public string ImageUrl {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public List<string> Type {get; set;} = []; //[Form1 type, Form 2 type]
    public List<string> Classes {get; set;} = [];        //[Form1 Class1, Form1 Class2, Form2 Class1, Form2 Class2, Combined Form Clas1, Combined Form Clas2]
    public string Stars {get; set;} = string.Empty;      //Unit Rarity
    public int Cost {get; set;}

    //Stats
    public int MaxHP {get; set;}
    public int MaxATK {get; set;}
    public int MaxRCV {get; set;}

    public List<string> PotentialAbilities {get; set;} = [];

    //Limit Break Expansion Flags
    public bool HasLimitBreakPlus {get; set;} = false;
    public bool HasRumbleLimitBreakPlus {get; set;} = false; 

    //Family & Tags
    public Family Family {get; set;} = new();       
    public Tags? Tags {get; set;}   

    //Navigation Properties
    public CharacterEvolution? PreEvolutionLink {get; set;}
    public CharacterEvolution? SuperEvolutionLink {get; set;}      
    public ICollection<ShopEntry> ShopEntries {get; set;} = [];


}

public class Family
{
    public List<string> Form1 {get;set;} = [];
    public List<string>? Form2 {get;set;}  
}

public class Tags
{
    public List<string> Form1 {get;set;} = [];
    public List<string>? Form2 {get;set;}  
}