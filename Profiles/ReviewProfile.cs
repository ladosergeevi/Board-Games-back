using AutoMapper;
using Board_Games.DTO_s.ReviewsDro_s;
using Board_Games.Entities;

namespace Board_Games.Profiles
{
    public class ReviewProfile : Profile
    {
        public ReviewProfile()
        {
            // DTO → Entity
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>();

            // Entity → DTO 
            CreateMap<Review, ReviewResponceDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.GameName, opt => opt.MapFrom(src => src.BoardGame.GamesName));
        }
    }
}
