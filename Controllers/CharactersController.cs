using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;
using crews_backend.Extensions;

namespace crews_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CharactersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CharactersController(AppDbContext context)
    {
        _context = context;
    } 

    //Retrieves all characters with their evolution links and shop entries.
    [HttpGet]
    public async Task<IActionResult> GetAllCharacters()
    {
        var rawcharacters = await _context.Characters 
            .AsNoTracking()
            .Include(c => c.PreEvolutionLink)
            .Include(c => c.SuperEvolutionLink)
            .Include(c => c.ShopEntries)
            .ToListAsync();

        var characters = rawcharacters.Select(c => c.ToSummaryDto()).ToList();

        return Ok(new { characters });
    }
}