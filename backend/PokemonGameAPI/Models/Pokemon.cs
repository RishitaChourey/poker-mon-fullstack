namespace PokemonGameAPI.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public string Type { get; set; } = "";
        public string ImageUrl { get; set; } = "";
    }
}