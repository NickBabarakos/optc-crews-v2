using crews_backend.Models.UnitAbilities;
namespace crews_backend.Models.UnitStructures;

public class SoloUnitAbilities
{
    public UnitAbilities Form1 {get; set;} = new();
    public Support SupportAbility {get; set;} = new(); 

}