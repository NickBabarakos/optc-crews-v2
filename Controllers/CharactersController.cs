using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using crews_backend.Data;
using crews_backend.DTOs;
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

    [HttpGet]
    public async Task<IActionResult> GetAllCharacters()
    {
        var response = await _context.Characters 
            .AsNoTracking()
            .CharacterSummaryDto()
            .ToListAsync();
        
        if(response == null || response.Count == 0)
        {
            return NotFound("No chracters found in the db");
        }  

        return Ok(response);
    }
}