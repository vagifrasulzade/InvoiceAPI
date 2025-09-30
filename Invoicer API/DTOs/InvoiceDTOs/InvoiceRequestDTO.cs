using Invoicer_API.DTOs.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.DTOs.InvoiceDTOs;

public class InvoiceRequestDTO : PaginationRequest
{
    [FromQuery(Name = "search")]

    public string? Search { get; set; }

    [FromQuery(Name = "startDate")]

    public DateTimeOffset? StartDate { get; set; }

    [FromQuery(Name = "endDate")]
    public DateTimeOffset? EndDate { get; set; }
}
