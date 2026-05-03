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
        var characters = await _context.Characters 
            .AsNoTracking()
            .ToListAsync();
        
        if(characters == null || characters.Count == 0)
        {
            return NotFound("No chracters found in the db");
        }

        var response = characters
            .AsQueryable()
            .CharacterSummaryDto()
            .ToList();
            
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCharacterDetails(int Id)
    {
        var currentQuery = _context.Characters.Where(c => c.Id == Id);

        var prevQuery = _context.Characters
            .Where(c => c.Id < Id)
            .OrderByDescending(c => c.Id)
            .Take(25);
        
        var nextQuery = _context.Characters
            .Where(c => c.Id > Id)
            .OrderBy(c => c.Id)
            .Take(25);
        
        var combinedQuery = currentQuery
            .Union(prevQuery)
            .Union(nextQuery)
            .OrderBy(c => c.Id);
        
        var response = await combinedQuery
            .CharacterDetailDto()
            .AsNoTracking()
            .ToListAsync();
        
        if(response == null || response.Count ==0)
        {
            return NotFound("No characters found in the db");
        }
        
        return Ok(response);
    }
}