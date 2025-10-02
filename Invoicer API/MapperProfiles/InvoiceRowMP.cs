using AutoMapper;
using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.Models;

namespace Invoicer_API.MapperProfiles;

public class InvoiceRowMP : Profile
{
    public InvoiceRowMP()
    {
        CreateMap<InvoiceRow, InvoiceRowDTO>();
        
        CreateMap<CreateInvoiceRowDTO, InvoiceRow>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.InvoiceId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Invoice, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore()); // Navigation property ignore

        CreateMap<UpdateInvoiceRowDTO, InvoiceRow>()
            .ForAllMembers(opt =>
                opt.Condition(
                (src, dest, srcMember) => srcMember != null
                )
            );
    }
}
