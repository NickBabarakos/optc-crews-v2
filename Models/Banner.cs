namespace crews_backend.Models;
public class Banner
{
    public int Id {get; set;}   
    public string Title {get; set;} = string.Empty;
    public string BannerType {get; set;} = string.Empty;
    public string ImageUrl {get; set;} = string.Empty;
    public DateTimeOffset StartDate {get; set;} 
    public DateTimeOffset EndDate {get; set;}
    public decimal ExclusiveChance {get; set;} 
    public NewCharactersId NewCharactersIds {get; set;} = new();
    public NewCharacterCount NewCharacterCount {get; set;} = new();
    public List<RecruitableChar> RecruitableChars {get; set;} = [];
    public List<Step> Steps {get; set;} = []; 
    public List<Gift> Gifts {get; set;} = [];
}


public class RecruitableChar
{
    public string Category {get; set;} = string.Empty;
    public int[] Ids {get; set;} = [];
    public int[]? RateBoosted {get; set;} = null;
    
}

public class NewCharactersId
{
    public int[]? NewLegendsIds {get; set;}
    public int[]? NewRareRecruitsIds {get; set;}
}

public class Step
{
    public int[] StepNumbers {get; set;} = [];
    public string StepType {get; set;} = string.Empty;
    public int LegendPoolCount {get; set;}
    public int? RareRecruitPoolCount {get; set;}
    public List<CharacterRate> CharacterRates {get;set;} =[];
}

public class CharacterRate
{
    public int[] Ids {get; set;} = [];
    public decimal[] Chances {get; set;} = [];
}

public class Gift
{
    public string Item {get; set;} = string.Empty;
    public int[] Steps {get; set;} = [];
}

public class NewCharacterCount
{
    public int NewLegendCount {get; set;}
    public int NewRareRecruitCount {get; set;}
}

