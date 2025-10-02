using Invoicer_API.Enums;
using Invoicer_API.Models.Entity;

namespace Invoicer_API.Models;

public class Invoice: BaseEntity
{
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public decimal TotalSum { get; set; }
    public string? Comment { get; set; } = string.Empty;

    public InvoiceStatus? Status { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public ICollection<InvoiceRow> Rows { get; set; } = new List<InvoiceRow>();

}

