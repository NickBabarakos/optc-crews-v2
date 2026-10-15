using crews_backend.DTOs;
using crews_backend.Models;

namespace crews_backend.Extensions;

public static class CharacterProjectionExtensions
{
    public static CharacterSummaryDto ToSummaryDto(this Character c)
    {
        return new CharacterSummaryDto
        {
            //Primitive scalar properties
            Id = c.Id,
            UnitType = c.UnitType,
            Name = c.Name,
            ImageUrl = c.ImageUrl,
            Category = c.Category,
            Type = c.Type,
            Classes = c.Classes,
            Stars = c.Stars,
            Cost = c.Cost,
            MaxHP = c.MaxHP,
            MaxATK = c.MaxATK, 
            MaxRCV = c.MaxRCV,

            //JSONB 1-to-1 Objects
            Family = c.Family != null ? new FamilyDto
            {
                Form1 = c.Family.Form1 ?? [],
                Form2 = c.Family.Form2 
            } : new FamilyDto(),

            Tags = c.Tags != null ? new TagsDto
            {
                Form1 = c.Tags.Form1 ?? [],
                Form2 = c.Tags.Form2
            }: new TagsDto(),
            
            //Primitive scaler properties
            PotentialAbilities = c.PotentialAbilities,
            HasLimitBreakPlus = c.HasLimitBreakPlus,
            HasRumbleLimitBreakPlus = c.HasRumbleLimitBreakPlus,
            
            Evolution = (c.SuperEvolutionLink != null || c.PreEvolutionLink != null) 
                ? new EvolutionDto
                {
                    PreEvolutionId = c.PreEvolutionLink?.PreEvolutionId, 
                    SuperEvolution = c.SuperEvolutionLink != null 
                        ? new SuperEvolutionDetailsDto
                        {
                            Id = c.SuperEvolutionLink.SuperEvolutionId,
                            Evolvers = c.SuperEvolutionLink.Evolvers ?? []
                        }: null
                }: null,
            UnitItems = (c.ShopEntries ?? [])
                .Where(se => se.EntryType == ShopEntryType.Unit)
                .Select(se => new ShopItemDto
                {
                    Shop = se.Shop.ToString(),
                    Price = se.Price,
                    Currency = se.Currency.ToString()
                }).ToList(),
            SkullItems = (c.ShopEntries ?? [])
                .Where(se => se.EntryType == ShopEntryType.Skull)
                .Select(se => new ShopItemDto
                {
                    Shop = se.Shop.ToString(),
                    Price = se.Price,
                    Currency = se.Currency.ToString()
                }).ToList()
        };
    } 
}