using AutoMapper;
using backend.Models;
using backend.Models.DTOs;
using backend.Models.Entities;

namespace backend.Helpers.Utils
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<User, UserResponse>().ReverseMap();
            CreateMap<WithPagination<User>, WithPagination<UserResponse>>()
            .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => src.Rows)).ReverseMap();
        }
    }
}
