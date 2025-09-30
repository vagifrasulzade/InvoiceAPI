using Invoicer_API.DTOs.InvoiceDTOs;

namespace Invoicer_API.DTOs.CustomerDTOs;

public class CustomerDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public IEnumerable<InvoiceDTO>? Invoices { get; set; } = new List<InvoiceDTO>();

}
