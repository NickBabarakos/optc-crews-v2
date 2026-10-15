using Microsoft.EntityFrameworkCore;
using crews_backend.DTOs;
using crews_backend.Models;

namespace crews_backend.Extensions;

public static class ShopsProjectionExtensions
{
    public static ShopCatalogDto ToShopCatalogDto(this IEnumerable<ShopEntry> entries)
    {
        return new ShopCatalogDto
        {
            //Table with all the copies in the shops
            Copies = entries
                .Where(e => e.EntryType == ShopEntryType.Unit && e.Character != null) 
                .GroupBy(e => e.Character!.Id) //Grouped by the Character Id of the copy
                .Select(g => 
                    {
                        var character = g.First().Character!;
                        return new CharacterShopItemDto
                        {
                            CharacterId = g.Key,
                            Name = character.Name,
                            Type = "Copy",
                            ImageUrl = character.ImageUrl,
                            Shops = g.Select(MapToListingDto).ToList() //We create a table with all the shops the item appears
                        };
                }).ToList(),

            //Table with all the skulls in the shops
            Skulls = entries
                .Where(e => e.EntryType == ShopEntryType.Skull && e.Character != null)
                .GroupBy(e => e.Character!.Id) //Grouped by the Character Id the skull belongs to 
                .Select(g =>  new SkullShopItemDto
                    {
                        CharacterId = g.Key,
                        Name = $"{g.First().Character!.Name} Skull",
                        Type = "Skull",
                        ImageUrl =  $"/evolvers_icons/skull-{g.Key}", //Custom path for the skull image
                        Shops = g.Select(MapToListingDto).ToList()
            }).ToList(),

            //Table with all the generic items of the game in the shops
            GameItems = entries
                .Where(e => e.EntryType == ShopEntryType.Item && e.Item != null)
                .GroupBy(e => e.Item!.Id)
                .Select(g =>{  
                    var item = g.First().Item!;
                    
                    return new GenericShopItemDto
                    {
                        ItemId = g.Key,
                        Name = item.Name,
                        Type = item.Category,
                        ImageUrl = item.ImageUrl,
                        Shops = g.Select(MapToListingDto).ToList()
                    };
            }).ToList(),

            //Table with all the chests that contain items 
            Chests = entries
                .Where(e => e.EntryType == ShopEntryType.Chest && e.Item != null)
                .GroupBy(e => e.Item!.Id)
                .Select(g =>
                {
                    var item = g.First().Item!;
                    return new ChestShopItemDto
                    {
                        ItemId = g.Key,
                        Name = item.Name,
                        Type ="Chest",
                        ImageUrl = item.ImageUrl,
                        Contents = (item.Contents ?? []).Select(MapToChestContentDto).ToList(), //We create a table with all the items in the chest
                        Shops = g.Select(MapToListingDto).ToList()
                    };
                })
                .ToList()
        };
    }

    private static ShopListingDto MapToListingDto(ShopEntry entry)
    {
        return new ShopListingDto
        {
            ShopEntryId = entry.Id,
            Shop = entry.Shop.ToString(),
            Price = entry.Price,
            Currency = entry.Currency.ToString(),
            Limit = entry.PurchaseLimit,
            Quantity = entry.Quantity,
            IsLimited = entry.IsLimited
        };
    }

    private static ChestContentDto MapToChestContentDto (ChestContent entry)
    {
        return new ChestContentDto
        {
            Name = entry.Name,
            Quantity = entry.Quantity,
            ImageUrl = entry.ImageUrl
        };
    }
}