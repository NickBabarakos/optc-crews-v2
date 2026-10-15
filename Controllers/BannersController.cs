using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;
using crews_backend.Extensions;

namespace crews_backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class BannersController : ControllerBase
{

    private readonly AppDbContext _context;

    public BannersController(AppDbContext context)
    {
        _context = context;
    }

    //Retrieves all banners.
    [HttpGet]
    public async Task<IActionResult> GetAllBanners()
    {
        var rawbanners = await _context.Banners
            .AsNoTracking()
            .ToListAsync();

        var banners = rawbanners
            .Select(b=> b.ToDetailDto())
            .ToList();

        return Ok(new { banners });
}
    
}