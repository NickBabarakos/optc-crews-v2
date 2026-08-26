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
            RayleighBazaar = MapToShopDto(allItems, Shop.Rayleigh_Bazaar),
            KizunaShop = MapToShopDto(allItems, Shop.Kizuna_Shop),
            TreasureBazaar = MapToShopDto(allItems, Shop.Treasure_Bazaar),
            RumbleShop = MapToShopDto(allItems, Shop.Rumble_Shop),
            PkaTicketExchange = MapToShopDto(allItems, Shop.PKA_Ticket_Exchange),
            MedalExchange = MapToShopDto(allItems, Shop.Medal_Exchange)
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