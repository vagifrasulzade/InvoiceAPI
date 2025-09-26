using Invoicer_API.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.DTOs.InvoiceDTOs;

public class InvoiceQueryFilter
{
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

   
    [FromQuery(Name = "userId")]
    public Guid? UserId { get; set; }

    [FromQuery(Name = "status")]
    public InvoiceStatus? Status { get; set; }

    [FromQuery(Name = "StartDate")]
    public DateTimeOffset? StartDate { get; set; }
    [FromQuery(Name = "EndDate")]
    public DateTimeOffset? EndDate { get; set; }

    [FromQuery(Name = "minAmount")]
    public decimal? MinAmount { get; set; }

    [FromQuery(Name = "maxAmount")]
    public decimal? MaxAmount { get; set; }

    [FromQuery(Name = "sortBy")]
    public string? SortBy { get; set; }

    [FromQuery(Name = "isDescending")]
    public bool IsDescending { get; set; } = false;

    [FromQuery(Name = "includeDeleted")]
    public bool IncludeDeleted { get; set; } = false;

    [FromQuery(Name = "includeRows")]
    public bool IncludeRows { get; set; } = false;



}
