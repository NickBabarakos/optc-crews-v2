namespace crews_backend.Models.UnitAbilities;

public class SuperSpecial
{
    public string Description {get;set;} = string.Empty;
    public string Criteria {get;set;} = string.Empty;
    public string? SpecialNotes {get; set;}
    public string? CriteriaNotes {get; set;}
}



/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        superSpecial: "string",
        superSpecialCriteria: "string",
        superSpecialNotes: "string",
        superSpecialCriteriaNotes: "string"
*/