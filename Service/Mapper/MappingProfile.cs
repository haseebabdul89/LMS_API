using AutoMapper;
using DataAccessLayer.Models;
using Service.ViewModels.Author;
using Service.ViewModels.User;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Service.Mappings
{
    public class MappingProfile : AutoMapper.Profile
    {
        public MappingProfile()
        {
            CreateMap<Author, AuthorRequestDto>().ReverseMap();
            CreateMap<User, UserViewModel>().ReverseMap();
        }
    }
}