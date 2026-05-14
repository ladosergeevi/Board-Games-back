using AutoMapper;
using Board_Games.Common;
using Board_Games.DTO_s.GamesDto;
using Board_Games.Services.Games_Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Board_Games.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var games = await _gameService.GetAllAsync();
                return Ok(ApiResponseExtensions.Success(games));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var game = await _gameService.GetByIdAsync(id);

                if (game == null)
                    return NotFound(ApiResponseExtensions.Fail("Game not found"));

                return Ok(ApiResponseExtensions.Success(game));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] GamesCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var created = await _gameService.CreateAsync(dto);
                return Ok(ApiResponseExtensions.Success(created, "Game created"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] GamesUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _gameService.UpdateAsync(id, dto);

                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("Game not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Game updated"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _gameService.DeleteAsync(id);

                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Game not found"));

                return Ok(ApiResponseExtensions.Success(null, "Deleted"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }
        [HttpGet("price")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByPrice([FromQuery] decimal min, [FromQuery] decimal max)
        {
            try
            {
                if (min < 0 || max < 0)
                    return BadRequest(ApiResponseExtensions.Fail("Price cannot be negative"));

                var result = await _gameService.GetByPriceRangeAsync(min, max);

                if (result == null || !result.Any())
                    return NotFound(ApiResponseExtensions.Fail("No games found in this price range"));

                return Ok(ApiResponseExtensions.Success(result));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page <= 0 || pageSize <= 0)
                    return BadRequest(ApiResponseExtensions.Fail("Invalid pagination parameters"));

                var result = await _gameService.GetPagedAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }
    }
}
