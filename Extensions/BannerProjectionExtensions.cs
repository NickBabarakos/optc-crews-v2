using crews_backend.DTOs;
using crews_backend.Models;

namespace crews_backend.Extensions;

public static class BannerProjectionExtensions
{
    public static BannerDetailDto ToDetailDto(this Banner b)
    {
        return new BannerDetailDto
        {
            //Primitive scalar properties
            Id = b.Id,
            Title = b.Title,
            BannerType = b.BannerType,
            ImageUrl = b.ImageUrl,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            ExclusiveChance = b.ExclusiveChance,
            
            //JSONB 1-to-1 Objects
            NewCharactersIds = b.NewCharactersIds != null ? new NewCharactersIdsDto
            {
                NewLegendsIds = b.NewCharactersIds.NewLegendsIds,
                NewRareRecruitsIds = b.NewCharactersIds.NewRareRecruitsIds
            } : new NewCharactersIdsDto(),

            NewCharacterCount = b.NewCharacterCount != null ? new NewCharacterCountDto
            {
                NewLegendCount = b.NewCharacterCount.NewLegendCount,
                NewRareRecruitCount = b.NewCharacterCount.NewRareRecruitCount
            } : new NewCharacterCountDto(),

            //JSONB Collections 
            RecruitableChars = (b.RecruitableChars ?? []).Select(rc => new RecruitableCharsDto
            {
                Category = rc.Category,
                Ids = rc.Ids ?? [],
                RateBoosted = rc.RateBoosted
            }),

            //Nested JSONB Collections 
            Steps = (b.Steps ?? []).Select(s => new StepsDto
            {
                StepNumbers = s.StepNumbers ?? [],
                StepType = s.StepType,
                LegendPoolCount = s.LegendPoolCount,
                RareRecruitPoolCount = s.RareRecruitPoolCount,
    
                CharacterRates = (s.CharacterRates ?? []).Select(cr => new CharacterRateDto
                    {
                        Ids = cr.Ids ?? [],
                        Chances = cr.Chances ?? []
                    })
            }),

            Gifts = (b.Gifts ?? []).Select(g => new GiftsDto
            {
                Item = g.Item,
                Steps = g.Steps ?? []
            })
        };
    }
}