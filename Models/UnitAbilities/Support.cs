namespace crews_backend.Models.UnitAbilities;

public class Support
{
    public List<string> Characters{get;set;} = [];
    public List<string> Description {get;set;} = [];
    public string? Notes {get;set;}
}

/* Το αντικειμενο μοιαζει ετσι στο ShankzDb:
    support: [
        Characters: "string",
        description: [
            "string1",
            "string2",
            "string3",
            "string4",
            "string5"
        ]
    ],
    supportNotes: "string"
*/