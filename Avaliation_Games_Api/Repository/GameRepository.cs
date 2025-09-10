using Avaliation_Games_Api.Core.DTOs;
using Avaliation_Games_Api.Interfaces;
using Avaliation_Games_Api.Models;

namespace Avaliation_Games_Api.Repository
{
    public class GameRepository :IGameRepository
    {
        public Game GetGameByNameAndYear(string name, int year)
        {
            var game = _context.Games.FirstOrDefault(g => g.Title == name && g.ReleaseYear  == year);
            return game;
        }

        public void PostGame(GameDTO gameDTO)
        {
            var Game = new Game()
            {
                Title = gameDTO.Title,
                ReleaseYear = gameDTO.ReleaseYear,
                Gender = gameDTO.Gender,
            };
            _context.Games.Add(Game);
            _context.SaveChanges();
        }
    }
}
