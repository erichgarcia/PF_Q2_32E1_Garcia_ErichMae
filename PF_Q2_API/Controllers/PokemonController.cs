using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_Q2_API.Data;
using PF_Q2_API.Models;

namespace PF_Q2_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PokemonController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPokemon()
        {
            var sql = @"
                SELECT 
                    Id,
                    Name,
                    Type,
                    ImageUrl,
                    Description
                FROM Pokemon
                ORDER BY ID
            ";

            var result = await _context.Database
                .SqlQueryRaw<PokemonModel>(sql)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPokemonByName(string name)
        {
            var sql = @"
                SELECT 
                    Id,
                    Name,
                    Type,
                    ImageUrl,
                    Description
                FROM Pokemon
                WHERE lower(Name) = lower({0})
            ";

            var result = await _context.Database
                .SqlQueryRaw<PokemonModel>(sql, name)
                .ToListAsync();

            var pokemon = result.FirstOrDefault();

            if (pokemon == null)
                return NotFound();

            return Ok(pokemon);
        }
    }
}