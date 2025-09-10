namespace Avaliation_Games_Api.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int ReleaseYear { get; set; }

        public float Price { get; set; }

        public string Gender { get; set; }

    }
}
