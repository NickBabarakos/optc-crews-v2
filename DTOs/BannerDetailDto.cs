namespace crews_backend.DTOs;

public record BannerDetailDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string BannerType { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public decimal ExclusiveChance { get; init; }
    public NewCharactersIdsDto NewCharactersIds { get; init; } = new();
    public NewCharacterCountDto NewCharacterCount { get; init; } = new();
    public IEnumerable<RecruitableCharsDto> RecruitableChars { get; init; } = [];
    public IEnumerable<StepsDto> Steps { get; init; } = [];
    public IEnumerable<GiftsDto> Gifts { get; init; } = [];
}

public record NewCharactersIdsDto
{
    public int[]? NewLegendsIds { get; init; }
    public int[]? NewRareRecruitsIds { get; init; }
}

public record NewCharacterCountDto
{
    public int NewLegendCount { get; init; }
    public int NewRareRecruitCount { get; init; }
}

public record RecruitableCharsDto
{
    public string Category { get; init; } = string.Empty;
    public int[] Ids { get; init; } = [];
    public int[]? RateBoosted { get; init; } = null;
}

public record StepsDto
{
    public int[] StepNumbers { get; init; } = [];
    public string StepType { get; init; } = string.Empty;
    public int LegendPoolCount { get; init; }
    public int? RareRecruitPoolCount { get; init; }
    public IEnumerable<CharacterRateDto> CharacterRates { get; init; } = [];
}

public record CharacterRateDto
{
    public int[] Ids { get; init; } = [];
    public decimal[] Chances { get; init; } = [];
}

public record GiftsDto
{
    public string Item { get; init; } = string.Empty;
    public int[] Steps { get; init; } = [];
}