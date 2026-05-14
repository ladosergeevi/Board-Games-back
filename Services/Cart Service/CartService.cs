using Board_Games.Data;
using Board_Games.DTO_s.CartDto;
using Board_Games.Entities;
using Microsoft.EntityFrameworkCore;

namespace Board_Games.Services.Cart_Service
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _db;

        public CartService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<CartResponseDto> GetCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartResponseDto> AddItemAsync(int userId, CartItemAddDto dto)
        {
            var game = await _db.Games.FindAsync(dto.GameId);
            if (game == null)
                throw new KeyNotFoundException($"Game with id {dto.GameId} not found");

            var cart = await GetOrCreateCartAsync(userId);

            var existingItem = cart.Items.FirstOrDefault(i => i.GameId == dto.GameId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    GameId = dto.GameId,
                    Quantity = dto.Quantity
                });
            }

            await _db.SaveChangesAsync();

            // Reload with includes
            cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartResponseDto> RemoveItemAsync(int userId, int cartItemId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                throw new KeyNotFoundException("Cart item not found");

            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();

            cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartResponseDto> UpdateItemAsync(int userId, int cartItemId, CartItemUpdateDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
            if (item == null)
                throw new KeyNotFoundException("Cart item not found");

            item.Quantity = dto.Quantity;
            await _db.SaveChangesAsync();

            cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await _db.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
            {
                _db.CartItems.RemoveRange(cart.Items);
                await _db.SaveChangesAsync();
            }
        }

        // ---------- helpers ----------

        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _db.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Game)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            return cart;
        }

        private static CartResponseDto MapToDto(Cart cart) => new CartResponseDto
        {
            CartId = cart.Id,
            Items = cart.Items.Select(i => new CartItemResponseDto
            {
                CartItemId = i.Id,
                GameId = i.GameId,
                GamesName = i.Game?.GamesName ?? "",
                Price = i.Game?.Price ?? 0,
                Quantity = i.Quantity,
                Imglink = i.Game?.imglink ?? ""  
            }).ToList()
        };
      }
    }
