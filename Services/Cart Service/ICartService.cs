using Board_Games.DTO_s.CartDto;

namespace Board_Games.Services.Cart_Service
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(int userId);
        Task<CartResponseDto> AddItemAsync(int userId, CartItemAddDto dto);
        Task<CartResponseDto> RemoveItemAsync(int userId, int cartItemId);
        Task<CartResponseDto> UpdateItemAsync(int userId, int cartItemId, CartItemUpdateDto dto);
        Task ClearCartAsync(int userId);
    }
}
