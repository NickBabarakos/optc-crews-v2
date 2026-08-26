using crews_backend.Models;

namespace crews_backend.DTOs;


public record BannerDetailDto
{
    public int Id {get; set;}
    public string Title {get; set;} = string.Empty;
    public string BannerType {get; set;} = string.Empty;
    public string ImageUrl {get; set;} = string.Empty;
    public DateTimeOffset StartDate {get; set;}
    public DateTimeOffset EndDate {get; set;}
    public decimal ExclusiveChance {get; set;}
    public NewCharactersIdsDto NewCharactersIds {get; set;} = new();
    public NewCharacterCountDto NewCharacterCount {get; set;} = new();
    public IEnumerable<RecruitableCharsDto> RecruitableChars {get; set;} = [];
    public IEnumerable<StepsDto> Steps {get; set;} = [];
    public IEnumerable<GiftsDto> Gifts {get; set;} = [];




}

public record NewCharactersIdsDto
{
    public int[]? NewLegendsIds {get; set;}
    public int[]? NewRareRecruitsIds {get; set;}
}

public record NewCharacterCountDto
{
    public int NewLegendCount {get; set;}
    public int NewRareRecruitCount {get; set;}
}

public record RecruitableCharsDto
{
    public string Category {get; set;} = string.Empty;
    public int[] Ids {get; set;} = [];
    public int[]? RateBoosted {get; set;} = null;
}

public record StepsDto
{
    public int[] StepNumbers {get; set;} = [];
    public string StepType {get; set;} = string.Empty;
    public string[] LastPosterLabels {get; set;} = [];
    public decimal[]? NewLegendRates {get; set;} = null;
    public decimal[]? NewRareRecruitRates {get; set;} = null;
    public int[]? Discount {get; set;} = null;
    public int? AllPostersRedChance {get; set;} 
    public int LegendPoolCount {get; set;}
    public int? RareRecruitPoolCount {get; set;}
}

public record GiftsDto
{
    public string Item {get; set;} = string.Empty;
    public int[] Steps {get; set;} = [];
}