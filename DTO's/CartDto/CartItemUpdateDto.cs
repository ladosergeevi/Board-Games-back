using System.ComponentModel.DataAnnotations;

namespace Board_Games.DTO_s.CartDto
{
    public class CartItemUpdateDto
    {
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}
