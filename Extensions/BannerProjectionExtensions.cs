using crews_backend.DTOs;
using crews_backend.Models;
using Microsoft.EntityFrameworkCore;


namespace crews_backend.Extensions;

public static class BannerProjectionExtensions
{
    public static IQueryable<BannerDetailDto> BannerDetailDto(this IQueryable<Banners> query)
    {
        return query.Select(b => new BannerDetailDto
        {
            Id =  b.Id,
            Title = b.Title,
            BannerType = b.BannerType,
            ImageUrl = b.ImageUrl,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            ExclusiveChance = b.ExclusiveChance,
            NewCharactersIds = new NewCharactersIdsDto
            {
                NewLegendsIds = b.NewCharactersIds.NewLegendsIds,
                NewRareRecruitsIds = b.NewCharactersIds.NewRareRecruitsIds
                
            },
            NewCharacterCount = new NewCharacterCountDto
            {
                NewLegendCount = b.NewCharacterCount.NewLegendCount,
                NewRareRecruitCount = b.NewCharacterCount.NewRareRecruitCount
            },
            RecruitableChars = b.RecruitableChars.Select(rc => new RecruitableCharsDto
            {
                Category = rc.Category,
                Ids = rc.Ids,
                RateBoosted = rc.RateBoosted
            }),
            Steps = b.Steps.Select(s => new StepsDto
            {
                StepNumbers = s.StepNumbers,
                StepType = s.StepType,
                LastPosterLabels = s.LastPosterLabels,
                NewLegendRates = s.NewLegendRates,
                NewRareRecruitRates = s.NewRareRecruitRates,
                Discount = s.Discount,
                LegendPoolCount = s.LegendPoolCount,
                AllPostersRedChance = s.AllPostersRedChance,
                RareRecruitPoolCount = s.RareRecruitPoolCount
            }),
            Gifts = b.Gifts.Select(g => new GiftsDto
            {
                Item = g.Item,
                Steps = g.Steps
            })
        });
        
    }
    
}