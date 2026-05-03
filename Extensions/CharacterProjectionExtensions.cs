using System.Net.Sockets;
using crews_backend.DTOs;
using crews_backend.Models;

namespace crews_backend.Extensions;

public static class CharacterProjectionExtensions
{
    public static IQueryable<CharacterSummaryDto> CharacterSummaryDto(this IQueryable<Character> query)
    {
        return query.Select(c=> new CharacterSummaryDto
        {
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
            Family = new FamilyDto
            {
                Form1 = c.Family != null ? c.Family.Form1 : new List<string>(),
                Form2 = c.Family != null ? c.Family.Form2 : null
            },
            Tags = new TagsDto
            {
                Form1 = (c.Tags != null && c.Tags.Form1 != null) ? c.Tags.Form1 : new List<string>(),
                Form2 = c.Tags != null ? c.Tags.Form2 : null
            },
            Evolution = c.Evolution != null? new EvolutionDto
            {
                PreEvolutionId = c.Evolution.PreEvolutionId,
                SuperEvolutionId = c.Evolution.SuperEvolutionId
            } : null
        });
    } 

    public static IQueryable<CharacterDetailDto> CharacterDetailDto(this IQueryable<Character> query)
    {
        return query.Select(c => new CharacterDetailDto
        {
            Id = c.Id,
            Abilities = c.Abilities,

            UnitItems = (c.ShopItems ?? new List<ShopItem>())
                .Where(si => si.ItemType == ItemType.Unit)
                .Select(si=> new ShopItemDto
                {
                    Shop = si.Shop.ToString(),
                    Price = si.Price,
                    Currency = si.Currency.ToString()
                }).ToList(),
            
            SkullItems = (c.ShopItems ?? new List<ShopItem>())
                .Where(si => si.ItemType == ItemType.Skull)
                .Select(si => new ShopItemDto
                {
                    Shop = si.Shop.ToString(),
                    Price = si.Price,
                    Currency = si.Currency.ToString()
                }).ToList()
            
        });
    }
}
