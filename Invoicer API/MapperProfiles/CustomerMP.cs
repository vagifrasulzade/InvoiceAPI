using AutoMapper;
using Invoicer_API.DTOs.CustomerDTOs;
using Invoicer_API.Models;

namespace Invoicer_API.MapperProfiles;

public class CustomerMP : Profile
{
    public CustomerMP()
    {
        CreateMap<Customer, CustomerDTO>();
        
        CreateMap<CreateCustomerDTO, Customer>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Invoices, opt => opt.MapFrom(src => new List<Invoice>()))
            .ForMember(dest => dest.User, opt => opt.Ignore()); // Navigation property ignore

        CreateMap<UpdateCustomerDTO, Customer>()
            .ForAllMembers(opt =>
                opt.Condition(
                (src, dest, srcMember) => srcMember != null
                )
            );
    }
}
