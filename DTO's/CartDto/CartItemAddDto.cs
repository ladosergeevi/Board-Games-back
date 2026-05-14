using System.ComponentModel.DataAnnotations;

namespace Board_Games.DTO_s.CartDto
{
    public class CartItemAddDto
    {
        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; } = 1;
    }
}
