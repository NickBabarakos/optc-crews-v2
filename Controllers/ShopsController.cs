using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;
using crews_backend.Extensions;
using crews_backend.DTOs;

namespace crews_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShopsController(AppDbContext context)
    {
        _context = context;
    }

    //Retrives all shop entries and groups them in four lists(Copies, Skulls, Items,Chests )
    [HttpGet]
    public async Task<IActionResult> GetAllShops()
    {
        var entries = await _context.ShopEntries
            .AsNoTracking()
            .Include(se => se.Character)
            .Include(se => se.Item)
            .ToListAsync();

        var catalog = entries.ToShopCatalogDto();

        return Ok(catalog);
    }
}
