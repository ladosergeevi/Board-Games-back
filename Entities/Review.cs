using System.ComponentModel.DataAnnotations;

namespace Board_Games.Entities
{
    public class Review
    {
        public int Id { get; set; }

        [StringLength(300, ErrorMessage = "Review must be 300 characters or lower!")]
        public string Text { get; set; }

        [Range(1,5, ErrorMessage ="Rating must be between 1-5!")]
        public int Rating { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int BoardGameId { get; set; }   
        public BoardGames BoardGame { get; set; } = null!;

    }
}
