using AutoMapper;
using Board_Games.DTO_s.CartDto;
using Board_Games.Entities;

namespace Board_Games.Profiles
{
    public class CartProfile : Profile
    {
        public CartProfile()
        {
            CreateMap<CartItem, CartItemResponseDto>()
                .ForMember(dest => dest.GamesName, opt => opt.MapFrom(src => src.Game.GamesName))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Game.Price))
                .ForMember(dest => dest.CartItemId, opt => opt.MapFrom(src => src.Id));

            CreateMap<Cart, CartResponseDto>()
                .ForMember(dest => dest.CartId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
