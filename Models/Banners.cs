namespace crews_backend.Models;
public class Banners
{
    public int Id {get; set;}   //Banner ID
    public string Title {get; set;} = string.Empty;
    public string BannerType {get; set;} = string.Empty;
    public string ImageUrl {get; set;} = string.Empty;
    public DateTimeOffset StartDate {get; set;} 
    public DateTimeOffset EndDate {get; set;}
    public decimal ExclusiveChance {get; set;} 
    public NewCharactersIds NewCharactersIds {get; set;} = new();
    public NewCharacterCount NewCharacterCount {get; set;} = new();
    public List<RecruitableChars> RecruitableChars {get; set;} = [];
    public List<Steps> Steps {get; set;} = []; 
    public List<Gifts> Gifts {get; set;} = [];
}


public class RecruitableChars
{
    public string Category {get; set;} = string.Empty;
    public int[] Ids {get; set;} = [];
    public int[]? RateBoosted {get; set;} = null;
    
}

public class NewCharactersIds
{
    public int[]? NewLegendsIds {get; set;}
    public int[]? NewRareRecruitsIds {get; set;}
}

public class Steps
{
    public int[] StepNumbers {get; set;} = [];
    public string StepType {get; set;} = string.Empty;
    public string[] LastPosterLabels {get; set;} = [];
    public decimal[]? NewLegendRates {get; set;} 
    public decimal[]? NewRareRecruitRates {get; set;}
    public int[]? Discount {get; set;}
    public int? AllPostersRedChance {get; set;}
    public int LegendPoolCount {get; set;}
    public int? RareRecruitPoolCount {get; set;}
}

public class Gifts
{
    public string Item {get; set;} = string.Empty;
    public int[] Steps {get; set;} = [];
}

public class NewCharacterCount
{
    public int NewLegendCount {get; set;}
    public int NewRareRecruitCount {get; set;}
}

