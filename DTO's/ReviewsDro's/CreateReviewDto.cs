using Board_Games.Entities;
using System.ComponentModel.DataAnnotations;

namespace Board_Games.DTO_s.ReviewsDro_s
{
    public class CreateReviewDto
    {
        [StringLength(300, ErrorMessage = "Review must be 300 characters or lower!")]
        public string Text { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1-5!")]
        public int Rating { get; set; }
        public int UserId { get; set; }

        public int BoardGameId { get; set; }
    }
}
