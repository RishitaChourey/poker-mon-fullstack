using Microsoft.AspNetCore.Mvc;
using PokemonGameAPI.Services;

namespace PokemonGameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly PokemonService _pokemonService;

        public PokemonController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> Get(string name)
        {
            var pokemon = await _pokemonService.GetPokemonAsync(name);
            if (pokemon == null) return NotFound();
            return Ok(pokemon);
        }
    }
}
