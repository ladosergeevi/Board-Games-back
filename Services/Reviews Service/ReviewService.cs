using AutoMapper;
using Board_Games.DTO_s.GamesDto;
using Board_Games.DTO_s.ReviewsDro_s;
using Board_Games.Entities;
using Board_Games.Repos;
using CarOnlineShop;
using Microsoft.EntityFrameworkCore;

namespace Board_Games.Services.Reviews_Service
{
    public class ReviewService : IReview
    {
        private readonly IMapper _mapper;
        private readonly IEfRepository<Review> _reviewRepo;
        private readonly IEfRepository<User> _userRepo;
        private readonly IEfRepository<BoardGames> _boardGameRepo;
        public ReviewService(
            IEfRepository<Review> reviewRepo,
            IEfRepository<User> userRepo,
            IEfRepository<BoardGames> boardGameRepo)
        {
            _reviewRepo = reviewRepo;
            _userRepo = userRepo;
            _boardGameRepo = boardGameRepo;
        }

        public async Task<ReviewResponceDto> CreateAsync(CreateReviewDto dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId)
                ?? throw new InvalidOperationException("User not found");

            var game = await _boardGameRepo.GetByIdAsync(dto.BoardGameId)
                ?? throw new InvalidOperationException("Board game not found");

            var review = new Review
            {
                Text = dto.Text,
                Rating = dto.Rating,
                UserId = user.Id,
                User = user,
                BoardGameId = game.Id,
                BoardGame = game
            };

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveChangesAsync();

            return MapToDto(review);
        }



        public async Task<List<ReviewResponceDto>> GetAllReviews()
        {
            var reviews = await _reviewRepo
                .Query()
                .Include(r => r.User)     
                .Include(r => r.BoardGame)
                .ToListAsync();

            return reviews.Select(MapToDto).ToList();
        }

        public async Task<ReviewResponceDto> GetReview(int id)
        {
            var review = await _reviewRepo
                .Query()
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id)
                ?? throw new InvalidOperationException("Review not found");

            return MapToDto(review);
        }

        public async Task<List<ReviewResponceDto>> GetByRatingAync(int rating)
        {
            var reviews = await _reviewRepo
                .Query()
                .Include(r => r.User)
                .Where(r => r.Rating == rating)
                .ToListAsync();

            return reviews.Select(MapToDto).ToList();
        }

        public async Task<ReviewResponceDto> UpdateAsync(int id, UpdateReviewDto dto)
        {
            var review = await _reviewRepo
                .Query()
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id)
                ?? throw new InvalidOperationException("Review not found");

            review.Text = dto.Text;
            review.Rating = dto.Rating;

            _reviewRepo.UpdateAsync(review);
            await _reviewRepo.SaveChangesAsync();

            return MapToDto(review);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var review = await _reviewRepo.GetByIdAsync(id);
            if (review == null)
                return false;

            _reviewRepo.DeleteAsync(review);
            await _reviewRepo.SaveChangesAsync();

            return true;
        }

        private static ReviewResponceDto MapToDto(Review review)
        {
            return new ReviewResponceDto
            {
                Id = review.Id,
                Text = review.Text,
                Rating = review.Rating,
                Username = review.User?.Username ?? "Unknown",
                GameName = review.BoardGame?.GamesName ?? "Unknown",
                UserId = review.UserId
            };
        }




        public async Task<PagedResult<ReviewResponceDto>> GetPagedAsync(int page, int pageSize)
        {
            var query = _reviewRepo.Query()
                .Include(r => r.User)
                .Include(r => r.BoardGame);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var reviews = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = reviews.Select(MapToDto).ToList();

            return new PagedResult<ReviewResponceDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }

    }
}
