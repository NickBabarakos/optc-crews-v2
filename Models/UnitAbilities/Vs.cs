namespace crews_backend.Models.UnitAbilities;

public class Vs
{
    public string Condition {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public string? Notes {get; set;}

}

/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        VSCondition: "string",
        VSSpecial: {
            character1: "string",
            character2: "string"
        },
        VsSpecialNotes: "string"

        Θα παιρνω το condition και το character 1 και θα το βαζω στο χαρακτηρα id.1 και το condition και characer2 και θα το βαζω
        στο id.2 και όταν ψαχνει καποιος τον χαρακτηρα και θα βλεπει το VS unit σαν συνολο θα παιρνω στοιχεια και απο τα δυο.

*/