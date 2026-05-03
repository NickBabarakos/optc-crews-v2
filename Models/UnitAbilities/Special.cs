namespace crews_backend.Models.UnitAbilities;

public class Special
{
    public string[] Version {get; set;} = []; //[LLB, LB] 0=Base 
    public int Stage {get; set;}
    public string? Name {get; set;}                           //Only Base gets the special name
    public string Description {get;set;} = string.Empty;
    public string? Notes {get; set;}
    
}