namespace Invoicer_API.DTOs.InvoiceRow;

public class UpdateInvoiceRowDTO
{
    public string Service { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    
}
