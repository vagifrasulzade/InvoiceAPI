namespace Invoicer_API.DTOs.InvoiceRowDTOs;

public class CreateInvoiceRowDTO
{
    public Guid InvoiceId { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    
}
