using Newtonsoft.Json.Linq;

namespace PokemonGameAPI.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PokemonGameAPI.Models.Pokemon?> GetPokemonAsync(string name)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{name}");
            var data = JObject.Parse(response);

            return new PokemonGameAPI.Models.Pokemon
            {
                Name = data["name"]?.ToString() ?? "",
                HP = (int?)data["stats"]?[0]?["base_stat"] ?? 0,
                Attack = (int?)data["stats"]?[1]?["base_stat"] ?? 0,
                Defense = (int?)data["stats"]?[2]?["base_stat"] ?? 0,
                Type = data["types"]?[0]?["type"]?["name"]?.ToString() ?? "",
                ImageUrl = data["sprites"]?["front_default"]?.ToString() ?? ""
            };
        }
    }
}
