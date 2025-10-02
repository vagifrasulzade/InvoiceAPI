using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.DTOs.Pagination;

namespace Invoicer_API.Services.Interfaces;

public interface IInvoiceRowService
{
    Task<PaginationListDTO<InvoiceRowDTO>> GetAllAsync(InvoiceRowRequestDTO requestDTO);

    Task<InvoiceRowDTO?> GetAsync(string? search, decimal? minSum, decimal? maxSum);

    Task<InvoiceRowDTO?> GetByIdAsync(Guid id);
    Task<InvoiceRowDTO> CreateAsync(CreateInvoiceRowDTO dto, Guid userId);
    Task<InvoiceRowDTO?> UpdateAsync(Guid id, UpdateInvoiceRowDTO dto);
    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);

    Task RemoveAsync(Guid id);


}
