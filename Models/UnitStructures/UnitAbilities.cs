using crews_backend.Models.UnitAbilities;
namespace crews_backend.Models.UnitStructures;

public class UnitAbilities
{
    public List<Captain> CaptainAbility {get; set;} = [];
    public List<Special> SpecialAbility {get; set; } = [];
    public List<Sailor> SailorAbilities {get; set;} = [];
}