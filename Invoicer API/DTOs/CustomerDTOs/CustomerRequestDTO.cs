using Invoicer_API.DTOs.Pagination;

namespace Invoicer_API.DTOs.CustomerDTOs;

public class CustomerRequestDTO : PaginationRequest
{
   
    public string? Search { get; set; }
}
