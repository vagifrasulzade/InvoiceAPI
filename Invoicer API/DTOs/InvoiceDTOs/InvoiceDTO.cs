using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.Enums;

namespace Invoicer_API.DTOs.InvoiceDTOs;

public class InvoiceDTO
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalSum { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }

    public InvoiceStatus Status { get; set; }

    public IEnumerable<InvoiceRowDTO>? InvoiceRows { get; set; } = new List<InvoiceRowDTO>();
    public string? Comment { get; set; } = string.Empty;
}
