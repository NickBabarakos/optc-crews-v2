using crews_backend.Models.UnitAbilities;
namespace crews_backend.Models.UnitStructures;

public class DualUnitAbilities
{
    public UnitAbilities Form1 {get;set;} = new();
    public UnitAbilities Form2 {get;set;} = new();
    public UnitAbilities? CombinedForm {get;set;}
    public Swap SwapAbility {get; set;} = new();
}