using Invoicer_API.DTOs.Pagination;

namespace Invoicer_API.DTOs.InvoiceRowDTOs;

public class InvoiceRowRequestDTO : PaginationRequest
{

    
    public string? Search { get; set; }

    public decimal? MinSum { get; set; }
    public decimal? MaxSum { get; set; }
}
