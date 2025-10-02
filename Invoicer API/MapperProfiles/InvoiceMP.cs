using AutoMapper;
using Invoicer_API.DTOs.InvoiceDTOs;
using Invoicer_API.Models;

namespace Invoicer_API.MapperProfiles;

public class InvoiceMP : Profile
{
    public InvoiceMP()
    {
        CreateMap<Invoice, InvoiceDTO>()
            .ForMember(dest => dest.InvoiceRows, opt => opt.MapFrom(src => src.Rows)); // Added: Map Rows to InvoiceRows

        CreateMap<CreateInvoiceDTO, Invoice>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.Rows, opt => opt.MapFrom(src => new List<InvoiceRow>()))
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore()); // Navigation properties ignore

        CreateMap<UpdateInvoiceDTO, Invoice>()
            .ForAllMembers(opt =>
                opt.Condition(
                (src, dest, srcMember) => srcMember != null
                )
            );
    }
}
