using Invoicer_API.Data;
using Invoicer_API.DTOs.Invoice;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.DTOs.User;
using Invoicer_API.Models;
using Invoicer_API.Services.Invoice;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : ControllerBase
{
    private readonly IInvoicesService _invoicesService;
    private readonly AppDbContext _db;
    public InvoiceController(IInvoicesService invoicesService, AppDbContext db)
    {
        _invoicesService = invoicesService;
        _db = db;
    }


    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest request,
        [FromQuery] InvoiceQueryFilter filter)
    {
        if (!filter.UserId.HasValue) return BadRequest("UserId is required.");
        

        return Ok(await _invoicesService.GetAllAsync(
            filter.UserId.Value,
            request.Page,
            request.PageSize,
            filter.Search,
            filter.Status,
            filter.StartDate,
            filter.EndDate,
            filter.MinAmount,
            filter.MaxAmount,
            filter.SortBy,
            filter.IsDescending,
            filter.IncludeDeleted,
            filter.IncludeRows
            ));

    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var invoice = await _invoicesService.GetByIdAsync(id);
        if (invoice == null) return NotFound($"Invoice with ID {id} not found");
        
        return Ok(invoice);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDTO dto)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == dto.UserId);
        if (!userExists) return BadRequest(new { error = "Invalid userId: user not found." });
        var invoice = await _invoicesService.CreateAsync(dto);
        return Ok(invoice);
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Edit([FromRoute] Guid id, [FromBody] UpdateInvoiceDTO dto)
    {
        var invoice = await _invoicesService.EditAsync(id, dto);
        if (invoice == null) return NotFound($"Invoice with ID {id} not found");
        
        return Ok(new { message = "Invoice Successfully Edit!" });

    }
    [HttpPatch("[action]/{id:guid}")]

    public async Task<IActionResult> ChangeStatus([FromRoute] Guid id, [FromQuery] Enums.InvoiceStatus status)
    {
        var invoice = await _invoicesService.ChangeStatusAsync(id, status);
        if (invoice == null) return NotFound($"Invoice with ID {id} not found");
        
        return Ok(new {message = "Invoice Successfully Change Status!"});
    }
    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> SoftDelete([FromRoute] Guid id)
    {
        await _invoicesService.SoftDeleteAsync(id);
        return Ok(new { message = "Invoice Successfully Soft-Deleted !!" });
    }
    //[HttpPatch("[action]/{id:guid}")]
    //public async Task<IActionResult> Recover([FromRoute] Guid id)
    //{


    //    await _invoicesService.RecoverAsync(id);
    //    return Ok(new { message = "Invoice Successfully Recovered !!" });

    //}

    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var delete = await _invoicesService.HardDeleteAsync(id);
        if (!delete) return NotFound($"Invoice with ID {id} not found");
        return Ok(new { message = "Invoice Successfully Deleted !!" });
    }

}
