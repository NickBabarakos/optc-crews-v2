using System.Linq;
using System.Threading.Tasks;
using crews_backend.DTOs;
using crews_backend.Models;
using Microsoft.EntityFrameworkCore;


namespace crews_backend.Extensions;

public static class ShopsProjectionExtensions
{
    public static async Task<ShopsDetailDto> ToShopsDetailDtoAsync(this IQueryable<ShopItem> query)
    {
        //Fetching all ShopItems to memory
        var allItems = await query.ToListAsync();

        return new ShopsDetailDto
        {
            Rayleigh_Bazaar = MapToShopDto(allItems, Shop.Rayleigh_Bazaar),
            Kizuna_Shop = MapToShopDto(allItems, Shop.Kizuna_Shop),
            Treasure_Bazaar = MapToShopDto(allItems, Shop.Treasure_Bazaar),
            Rumble_Shop = MapToShopDto(allItems, Shop.Rumble_Shop),
            PKA_Ticket_Exchange = MapToShopDto(allItems, Shop.PKA_Ticket_Exchange),
            Medal_Exchange = MapToShopDto(allItems, Shop.Medal_Exchange)
        };
    }

//Helper function
private static ShopDto MapToShopDto(List<ShopItem> items, Shop shopType)
    {
        return new ShopDto
        {
            Units = items
                .Where(i => i.Shop == shopType && i.ItemType == ItemType.Unit)
                .Select(i => new ShopItemInfoDto
                {
                    CharId = i.CharId,
                    Price = i.Price,
                    Currency = i.Currency.ToString()
                }).ToList(),
            
            Skulls = items 
                .Where(i => i.Shop == shopType && i.ItemType == ItemType.Skull)
                .Select(i => new ShopItemInfoDto
                {
                    CharId = i.CharId,
                    Price = i.Price,
                    Currency = i.Currency.ToString()
                }).ToList()
        };
    }
}