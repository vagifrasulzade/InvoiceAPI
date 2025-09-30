using Invoicer_API.Enums;

namespace Invoicer_API.DTOs.InvoiceDTOs;

public class CreateInvoiceDTO
{
    public Guid CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; } = string.Empty;





}
