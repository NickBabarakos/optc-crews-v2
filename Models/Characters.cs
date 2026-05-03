using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using crews_backend.Models.GeneralInfoStructures;
using crews_backend.Models.UnitAbilities;
using crews_backend.Models.UnitStructures;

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

    //Family & Tags
    public Family Family {get; set;} = new();       
    public Tags? Tags {get; set;}   

    public Evolution? Evolution {get; set;}            

    public Abilities? Abilities {get; set;} = new(); 

    public ICollection<ShopItem>? ShopItems {get; set;} 


}