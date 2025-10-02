
using Invoicer_API.Models;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.Enums;
using Invoicer_API.DTOs.InvoiceDTOs;


namespace Invoicer_API.Services.Interfaces;

public interface IInvoicesService
{
    Task< PaginationListDTO<InvoiceDTO> > GetAllAsync(InvoiceRequestDTO request);
    Task<InvoiceDTO?> GetAsync(DateTimeOffset? startDate, DateTimeOffset? endDate);


    Task< InvoiceDTO? > GetByIdAsync(Guid id);

    Task< InvoiceDTO? >CreateAsync(CreateInvoiceDTO dto, Guid userId);
    Task< InvoiceDTO? >UpdateAsync(Guid id, UpdateInvoiceDTO dto );
    Task< InvoiceDTO? > ChangeStatusAsync(Guid id, InvoiceStatus status);
   
    Task RemoveAsync(Guid id);
    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);

    Task InvoiceTotalSum(Guid id);
}
