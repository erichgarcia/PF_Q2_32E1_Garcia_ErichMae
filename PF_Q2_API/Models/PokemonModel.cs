namespace PF_Q2_API.Models
{
    public class PokemonModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Type { get; set; } = "";

        public string ImageUrl { get; set; } = "";

        public string Description { get; set; } = "";
    }
}