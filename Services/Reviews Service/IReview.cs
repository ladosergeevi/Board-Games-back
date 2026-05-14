using Board_Games.DTO_s.GamesDto;
using Board_Games.DTO_s.ReviewsDro_s;
using CarOnlineShop;

namespace Board_Games.Services.Reviews_Service
{
    public interface IReview
    {
        Task<List<ReviewResponceDto>> GetAllReviews();
        Task<ReviewResponceDto> GetReview(int id);
        Task<ReviewResponceDto> CreateAsync(CreateReviewDto dto);
        Task<ReviewResponceDto> UpdateAsync(int id, UpdateReviewDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<ReviewResponceDto>> GetByRatingAync(int rating);
        Task<PagedResult<ReviewResponceDto>> GetPagedAsync(int page, int pageSize);
    }
}
