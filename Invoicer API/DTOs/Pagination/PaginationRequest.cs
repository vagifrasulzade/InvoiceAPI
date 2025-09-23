using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Invoicer_API.DTOs.Pagination;

public class PaginationRequest
{
    [Required]
    [FromQuery(Name = "page")]
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Required]
    [FromQuery(Name = "pageSize")]
    [Range(1, int.MaxValue)]
    public int PageSize { get; set; } = 10;
}
