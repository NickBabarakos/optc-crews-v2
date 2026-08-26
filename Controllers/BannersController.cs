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

    [HttpGet]
    public async Task<IActionResult> GetAllBanners()
    {
        var rawbanners = await _context.Banners
            .AsNoTracking()
            .ToListAsync();
        
        if (rawbanners == null || rawbanners.Count == 0)
        {
            return NotFound("No Banners Found in the DB");
        }

        var banners = rawbanners.AsQueryable()
            .BannerDetailDto()
            .ToList();


        
        return Ok(new { banners});
        
    }
    
}