using crews_backend.Models.UnitAbilities;
namespace crews_backend.Models.UnitStructures;

public class VsUnitAbilities
{
    public UnitAbilities Form1 {get;set;} = new();
    public UnitAbilities Form2 {get;set;} = new();
    public Vs VsAbility {get; set;} = new();
}