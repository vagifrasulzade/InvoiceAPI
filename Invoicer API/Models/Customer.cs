using Invoicer_API.Models.Entity;

namespace Invoicer_API.Models;

public class Customer: BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
