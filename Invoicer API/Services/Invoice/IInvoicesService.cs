using Invoicer_API.DTOs;
using Invoicer_API.DTOs.Invoice;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.Enums;
using Invoicer_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.Services.Invoice;

public interface IInvoicesService
{
    Task< PaginationListDTO<InvoiceDTO> > GetAllAsync(
        Guid userId,
        int page, 
        int pageSize, 
        string? search, 
        InvoiceStatus? status, 
        DateTimeOffset? startDate,
        DateTimeOffset? endDate,
        decimal? minAmount, 
        decimal? maxAmount, 
        string? sortBy, 
        bool isDescending, 
        bool includeDeleted,
        bool includeRows

        ); 
    Task< InvoiceDTO? >GetByIdAsync(Guid id);

    Task< InvoiceDTO? >CreateAsync(CreateInvoiceDTO dto);
    Task< InvoiceDTO? >EditAsync(Guid id, UpdateInvoiceDTO dto );
    Task< InvoiceDTO? > ChangeStatusAsync(Guid id, InvoiceStatus status);
   
    //Task<bool> DeleteAsync(Guid id);
    Task<bool> HardDeleteAsync(Guid id);
    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);
}
