using Invoicer_API.DTOs.InvoiceRow;

namespace Invoicer_API.Services.InvoiceRow;

public interface IInvoiceRowService
{
    Task<List<InvoiceRowDTO>> GetAllInvoiceRowsAsync(string? search);
    Task<InvoiceRowDTO?> GetInvoiceRowByIdAsync(Guid id);
    Task<InvoiceRowDTO> CreateInvoiceRowAsync(CreateInvoiceRowDTO dto);
    Task<InvoiceRowDTO?> UpdateInvoiceRowAsync(Guid id, UpdateInvoiceRowDTO dto);
    Task<bool> DeleteInvoiceRowAsync(Guid id);

    //Task<DTOs.InvoiceRow.InvoiceRowDTO?> GetInvoiceRowById(Guid id);
    //Task<List<DTOs.InvoiceRow.InvoiceRowDTO>> GetAllInvoiceRows();
}
