using Invoicer_API.Data;
using Invoicer_API.DTOs.InvoiceDTOs;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.DTOs.Validation.InvoiceValidations;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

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
    public async Task<IActionResult> GetAll([FromQuery] InvoiceRequestDTO request)
    {
        var invoices = await _invoicesService.GetAllAsync(request);
        return Ok(invoices);

    }
    [HttpGet("[action]")]
    public async Task<IActionResult> Get([FromQuery] DateTimeOffset? startDate, DateTimeOffset? endDate)
    {
        var invoices = await _invoicesService.GetAsync(startDate,endDate);
        return Ok(invoices);
    }
    [HttpGet("[action]/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var invoice = await _invoicesService.GetByIdAsync(id);
        //if (invoice == null) return NotFound($"Invoice with ID {id} not found");

        return Ok(invoice);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDTO dto)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == dto.CustomerId);
        if (!customerExists) return BadRequest(new { error = "Invalid customerId: customer not found." });

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                         ?? User.FindFirst("sub")
                         ?? User.FindFirst("id");

        if (userIdClaim == null) return Unauthorized("User ID claim not found in token");


        if (!Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized($"Invalid user ID format in token: {userIdClaim.Value}");

        var invoice = await _invoicesService.CreateAsync(dto,userId);
        return Ok(invoice);
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateInvoiceDTO dto)
    {
        var validateResult = await new UpdateInvoiceValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        var invoice = await _invoicesService.UpdateAsync(id, dto);

        return Ok(new { message = "Invoice Successfully Updated !", invoice });


    }
    [HttpPatch("[action]/{id:guid}")]

    public async Task<IActionResult> ChangeStatus([FromRoute] Guid id, [FromQuery] Enums.InvoiceStatus status)
    {
        var invoice = await _invoicesService.ChangeStatusAsync(id, status);
        if (invoice == null) return NotFound($"Invoice with ID {id} not found");

        return Ok(new { message = "Invoice Successfully Change Status!" , invoice});
    }
    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> SoftDelete([FromRoute] Guid id)
    {
        await _invoicesService.SoftDeleteAsync(id);
        return Ok(new { message = "Invoice Successfully Soft-Deleted !!" });
    }
    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> Recover([FromRoute] Guid id)
    {


        await _invoicesService.RecoverAsync(id);
        return Ok(new { message = "Invoice Successfully Recovered !!" });

    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _invoicesService.RemoveAsync(id);
        return Ok(new { message = "Invoice Successfully Deleted !!" });
    }

}
