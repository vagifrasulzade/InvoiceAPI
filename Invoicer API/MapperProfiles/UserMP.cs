using AutoMapper;
using Invoicer_API.DTOs.UserDTOs;
using Invoicer_API.Models;

namespace Invoicer_API.MapperProfiles;

public class UserMP : Profile
{
    public UserMP()
    {
        CreateMap<User, UserDTO>();
        CreateMap<CreateUserDTO, User>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Customers, opt => opt.MapFrom(src => new List<Customer>()))
            .ForMember(dest => dest.Invoices, opt => opt.MapFrom(src => new List<Invoice>()));
        
        CreateMap<UpdateUserDTO, User>()
            .ForAllMembers(opt =>
                opt.Condition(
                (src, dest, srcMember) => srcMember != null
                )
            );
    }
}
