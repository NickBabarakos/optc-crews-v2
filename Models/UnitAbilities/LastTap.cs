namespace crews_backend.Models.UnitAbilities;

public class LastTap
{
    public string Condition {get;set;}= string.Empty;
    public List<string> Description {get;set;} = [];
    public string? Notes {get;set;} 
    
}

/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        lastTap: {
            condition: "string",
            description: [
                "string1",
                "string2",
                "string3",
                "string4",
                "string5"
            ]
        },
        lastTapNotes: "string",
*/