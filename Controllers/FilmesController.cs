using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EAD._19._09._25.Data;
using EAD._19._09._25.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EAD._19._09._25.Controllers
{
    [ApiController]
    [Route("filmes")]
    public class FilmesController : ControllerBase
    {
        private readonly FilmeContext _context;

        public FilmesController(FilmeContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Filme>>> Get()
        {
            return Ok(await _context.Filmes.ToListAsync());
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Filme>> GetById(int id)
        {
            var filme = await _context.Filmes.FindAsync(id);
            if (filme == null)
                return NotFound("Filme não encontrado!");
            return Ok(filme);
        }

        
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Filme>>> BuscarPorGenero([FromQuery] string genero)
        {
            var filmes = await _context.Filmes
                .Where(f => f.Genero.Contains(genero))
                .ToListAsync();
            return Ok(filmes);
        }

        
        [HttpPost]
        public async Task<ActionResult<Filme>> Post(Filme filme)
        {
            _context.Filmes.Add(filme);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = filme.Id }, filme);
        }
    }
}
