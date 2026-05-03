namespace crews_backend.Models.UnitAbilities;

public class Rush
{
    public List<string> Condition {get; set;} = [];
    public List<string> Description {get;set;} = [];
    public List<string> Stats {get; set;} = [];
}



/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        rush: {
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
            ],
            stats: [
                "string1",
                "string2",
                "string3",
                "string4",
                "string5"
            ]
        }
*/