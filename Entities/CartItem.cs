namespace Board_Games.Entities
{
    public class CartItem
    {
        public int Id { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int GameId { get; set; }
        public BoardGames Game { get; set; } = null!;

        public int Quantity { get; set; } = 1;
    }
}
