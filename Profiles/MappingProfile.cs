using AutoMapper;
using RegisterAndLogin.DTOs;
using RegisterAndLogin.Models;
namespace RegisterAndLogin.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Register, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); 
            CreateMap<User, AuthResponse>();
        }
    }

}
