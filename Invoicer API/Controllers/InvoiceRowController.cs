using Invoicer_API.DTOs.InvoiceRow;
using Invoicer_API.Services.InvoiceRow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoiceRowController : ControllerBase
{
    private readonly IInvoiceRowService _invoiceRow;
    public InvoiceRowController(IInvoiceRowService invoiceRow)
    {
        _invoiceRow = invoiceRow;
    }
    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll(string search)
    {
        var invoiceRows = await _invoiceRow.GetAllInvoiceRowsAsync(search);
        return Ok(invoiceRows);
    }
    [HttpGet("[action]/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var invoiceRow = await _invoiceRow.GetInvoiceRowByIdAsync(id);
        if (invoiceRow == null) return NotFound($"Invoice Row with ID {id} not found.");
        return Ok(invoiceRow);
    }
    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceRowDTO dto)
     {
         var invoiceExits = await _invoiceRow.CreateInvoiceRowAsync(dto);
            if (invoiceExits == null) return BadRequest("Failed to create Invoice Row.");

            var invoicerow = await _invoiceRow.CreateInvoiceRowAsync(dto);
            return Ok(invoicerow);

    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateInvoiceRowDTO dto)
    {
        var updatedRow = await _invoiceRow.UpdateInvoiceRowAsync(id, dto);
        if (updatedRow == null) return NotFound($"Invoice Row with ID {id} not found or update failed.");
        return Ok(updatedRow);
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var deleted = await _invoiceRow.DeleteInvoiceRowAsync(id);
        if (!deleted) return NotFound($"Invoice Row with ID {id} not found.");
        return Ok(new { message = "Invoice Row Successfully Deleted !!" });

    }


}
