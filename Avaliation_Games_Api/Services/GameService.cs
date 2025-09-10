using Avaliation_Games_Api.Core.DTOs;
using Avaliation_Games_Api.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Avaliation_Games_Api.Services
{
    public class GameService : IGameService
    {
        public readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }
        public void PostGame(GameDTO game)
        {
            if (game.Title == null)
            {
                throw new Exception("O Título do Jogo não pode ser vazio.");
            }

            if (game.ReleaseYear < 1958)
            {
                throw new Exception("Não existiam jogos antes de 1958.");
            }
            
            if (game.ReleaseYear == null)
            {
                throw new Exception("O Ano de Lançamento não pode ser vazio.");
            }

            if (game.Gender == null)
            {
                throw new Exception("O Gênero do Jogo não pode ser vazio.");
            }
            string title = game.Title;
            int year = game.ReleaseYear;

            var searchGame = _gameRepository.GetGameByNameAndYear(title, year);

            if (searchGame != null)
            {
                throw new Exception("Jogo já existe em nossa base de dados.");
            }

            _gameRepository.PostGame(game);
        }

    }
}
