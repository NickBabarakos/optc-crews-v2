using crews_backend.Models.UnitAbilities;
namespace crews_backend.Models.UnitStructures;


public class Abilities
{
    public SoloUnitAbilities? SoloUnitAbilities {get; set;}
    public DualUnitAbilities? DualUnitAbilities {get; set;}
    public VsUnitAbilities? VsUnitAbilities{get; set;}
    public List<Potential> PotentialAbilities {get; set;} = [];
    public SuperSpecial? SuperSpecial {get; set;}
    public SuperTandem? SuperTandem {get; set;}
    public LastTap? LastTap {get;set;} 
    public Rush? Rush {get; set;}
}