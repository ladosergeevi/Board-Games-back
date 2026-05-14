using Board_Games.Entities;
using System.ComponentModel.DataAnnotations;

namespace Board_Games.DTO_s.ReviewsDro_s
{
    public class ReviewResponceDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public int Rating { get; set; }
        public string Username { get; set; } = null!;
        public string GameName { get; set; } = null!;
        public int UserId { get; set; }
    }

}
