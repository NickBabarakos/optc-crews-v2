namespace crews_backend.Models.UnitAbilities;

public class Potential
{
    public string Name {get; set;} = string.Empty;
    public List<string> Description {get;set;} = [];
    
}

/* Το αντικειμενο μοιαζει ετσι στο ShankzDb:
    potential: [
        {
            Name: "string",
            description: [
                "string1",
                "string2",
                "string3",
                "string4",
                "string5"
            ]
        },
        ...
    ]

    Παιρνουμε το 1 αντικειμενο εδω και ο πινακας φτιαχνεται στο Abilities
*/