using Board_Games.Common;
using Board_Games.DTO_s.ReviewsDro_s;
using Board_Games.Services.Reviews_Service;
using Microsoft.AspNetCore.Mvc;

namespace Board_Games.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReview _reviewService;

        public ReviewController(IReview reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllReviews();
            return Ok(ApiResponseExtensions.Success(reviews));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var review = await _reviewService.GetReview(id);
                return Ok(ApiResponseExtensions.Success(review));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponseExtensions.Fail(ex.Message));
            }
        }

        [HttpGet("rating/{rating}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByRating(int rating)
        {
            var reviews = await _reviewService.GetByRatingAync(rating);
            return Ok(ApiResponseExtensions.Success(reviews));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            var review = await _reviewService.CreateAsync(dto);
            return Ok(ApiResponseExtensions.Success(review));
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewDto dto)
        {
            try
            {
                var review = await _reviewService.UpdateAsync(id, dto);
                return Ok(ApiResponseExtensions.Success(review));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponseExtensions.Fail(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _reviewService.DeleteAsync(id);

            if (!success)
                return NotFound(ApiResponseExtensions.Fail("Review not found"));

            return Ok(ApiResponseExtensions.Success(null, "Review deleted"));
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

                var result = await _reviewService.GetPagedAsync(page, pageSize);

                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }




    }
}
