namespace Board_Games.DTO_s.CartDto
{
    public class CartItemResponseDto
    {
        public int CartItemId { get; set; }
        public int GameId { get; set; }
        public string GamesName { get; set; } = null!;
        public int Price { get; set; }
        public int Quantity { get; set; }
        public int TotalPrice => Price * Quantity;
        public string Imglink { get; set; } = null!;
    }
}