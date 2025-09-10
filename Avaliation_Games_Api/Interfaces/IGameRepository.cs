using Avaliation_Games_Api.Core.DTOs;
using Avaliation_Games_Api.Models;

namespace Avaliation_Games_Api.Interfaces
{
    public interface IGameRepository
    {
        public Game GetGameByNameAndYear(string name, int year);

        public void PostGame(GameDTO gameDTO);
    }
}
