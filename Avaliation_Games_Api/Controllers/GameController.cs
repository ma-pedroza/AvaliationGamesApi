using Avaliation_Games_Api.Core.DTOs;
using Avaliation_Games_Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Avaliation_Games_Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        public readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = _gameService;
        }

        [HttpPost(Name = "PostGame")]

        public IActionResult postGame([FromBody] GameDTO gameDTO)
        {
            _gameService.postGame(gameDTO);

            return Ok();
        }
    }
}
