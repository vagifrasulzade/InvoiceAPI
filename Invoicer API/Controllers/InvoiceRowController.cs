using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.DTOs.Validation.InvoiceRowValidations;
using Invoicer_API.MapperProfiles;
using Invoicer_API.Models;
using Invoicer_API.Services.Implementations;
using Invoicer_API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class InvoiceRowController : ControllerBase
{
    private readonly IInvoiceRowService _invoiceRowService;
    
    public InvoiceRowController(IInvoiceRowService invoiceRowService)
    {
        _invoiceRowService = invoiceRowService;
    }

   

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] InvoiceRowRequestDTO request)
    {
        var invoiceRows = await _invoiceRowService.GetAllAsync(request);
        return Ok(invoiceRows);
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var invoiceRow = await _invoiceRowService.GetByIdAsync(id);
        if (invoiceRow == null) 
            return NotFound($"Invoice Row with ID {id} not found.");
        return Ok(invoiceRow);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceRowDTO dto)
    {
        var validateResult = await new CreateInvoiceRowValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                        ?? User.FindFirst("sub")
                        ?? User.FindFirst("id");

        if (userIdClaim == null) return Unauthorized("User ID claim not found in token");


        if (!Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized($"Invalid user ID format in token: {userIdClaim.Value}");

        var invoiceRow = await _invoiceRowService.CreateAsync(dto,userId);
        return Created("Invoice Row Successfully Created !!", invoiceRow);


    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateInvoiceRowDTO dto)
    {
        var validateResult = await new UpdateInvoiceRowValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        var invoiceRow = await _invoiceRowService.UpdateAsync(id, dto);
        return Ok(new { message = "Invoice Row Successfully Updated !", invoiceRow });

    }

    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> SoltDelete(Guid id)
    {

        await _invoiceRowService.SoftDeleteAsync(id);
        return Ok(new { message = "Invoice Row Successfully Soft-Deleted !" });

    }


    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> Recover(Guid id)
    {
        await _invoiceRowService.RecoverAsync(id);
        return Ok(new { message = "Invoice Row Successfully Recovered !" });

    }


    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _invoiceRowService.RemoveAsync(id);
        return Ok(new { message = "Invoice Row Successfully Deleted!" });
    }

}
