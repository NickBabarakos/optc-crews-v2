namespace crews_backend.Models.UnitAbilities;

public class Sailor
{
    public string LB {get;set;} = string.Empty; //Base, Base2, LB1, LB2
    public string Description {get;set;} = string.Empty;
    
}

/* Το αντικειμενο μοιαζει ετσι στο ShankzDb:
    sailor: {
        character1: "string",
        character2: "string",
        combined: "string",
        base: "string",
        level1: "string",
        level2: "string"
    }
    Δεν υπαρχουν όλα σε ολα τα αντικειμενα.
    Το character θα μπαινει στα dual/vs units στο 1ο unit, το character2 στο δευτερο, το combined μπαινει στην combined formed
    base και base2 τα εχουν χωρις llb, στο level1=LLB1, Level2=LLB1
*/