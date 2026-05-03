namespace crews_backend.Models.UnitAbilities;

public class Swap
{
    public string DescriptionBase {get;set;} = string.Empty;
    public string? DescriptionSuper {get; set;}
    public int? SuperTurns {get;set;}
    public string? Notes {get;set;}
}

/*
    Το αντικειμενο μοιαζει ετσι στο ShankzDb:
        swap: {
            base:"string",
            super:"string",
            superTurns: int
        },
        swapNotes: "string"

*/