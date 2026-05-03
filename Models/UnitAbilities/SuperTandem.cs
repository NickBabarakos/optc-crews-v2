namespace crews_backend.Models.UnitAbilities;

public class SuperTandem
{
    public List<string> Condition {get;set;} = [];
    public List<string> Description {get;set;} = [];
    public string? Notes {get; set;} 
}



/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        superTandem: {
            condition: "string",
            characterCondition: [
                "string1",
                "string2",
                "string3",
                "string4",
                "string5"
            ],
            description: [
                "string1",
                "string2",
                "string3",
                "string4",
                "string5"
            ]
        },
        superTandemNotes: "string"
    Δεν εχουν ολα condition, όσα εχουν , απλα κολλαει σε καθε αντικειμενο characterCondition απο μπροστα.
    Τα characterCondition κανουν match με τα descriptions.
*/