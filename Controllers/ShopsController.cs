using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;
using crews_backend.Extensions;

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

    [HttpGet]
    public async Task<IActionResult> GetAllShops()
    {
        var hasItems = await _context.ShopItems.AnyAsync();
        
        if(!hasItems)
        {
            return NotFound("No Shop Items in the Db!");
        }
        
        var response = await _context.ShopItems
            .AsNoTracking()
            .ToShopsDetailDtoAsync();

        return Ok(response);
        
    }
}

