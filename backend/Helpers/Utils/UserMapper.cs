using AutoMapper;
using backend_asp_template.Models;
using backend_asp_template.Models.DTOs;
using backend_asp_template.Models.Entities;

namespace backend_asp_template.Helpers.Utils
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
