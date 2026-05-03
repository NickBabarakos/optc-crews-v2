namespace crews_backend.Models.UnitAbilities;

public class Captain
{
    public string[] Version {get; set;} = [];  // [LLB, LB] 0=Base  
    public string Description {get; set;} = string.Empty;
    public string? Notes {get;set;}
}

//Σε δυο σημεια εχει CaptinNotes αντι για CaptainNotes, ορθογραφικο αλλα να το προσεξω