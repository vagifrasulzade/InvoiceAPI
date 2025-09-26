namespace Invoicer_API.DTOs.InvoiceDTOs;

public class UpdateInvoiceDTO
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; } = string.Empty;

}
