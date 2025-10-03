using Invoicer_API.Models.Entity;

namespace Invoicer_API.Models;

public class InvoiceRow:BaseEntity
{
    public string Service { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Quantity { get; set; } 
    public decimal Sum { get; set; }

    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
}
