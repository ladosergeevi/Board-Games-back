namespace Board_Games.DTO_s.CartDto
{
    public class CartResponseDto
    {
        public int CartId { get; set; }
        public List<CartItemResponseDto> Items { get; set; } = new();
        public int GrandTotal => Items.Sum(i => i.TotalPrice);
    }
}
