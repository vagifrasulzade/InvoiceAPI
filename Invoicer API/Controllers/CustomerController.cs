using FluentValidation;
using Invoicer_API.DTOs.CustomerDTOs;
using Invoicer_API.DTOs.Validation.CustomerValidations;
using Invoicer_API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] CustomerRequestDTO request)
    {
        var customers = await _customerService.GetAllAsync(request);
        return Ok(customers);
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> Get([FromQuery] string? search)
    {
        var customers = await _customerService.GetAsync(search);
        return Ok(customers);
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var customers = await _customerService.GetByIdAsync(id);


        return Ok(customers);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDTO dto)
    {
        var validateResult = await new CreateCustomerValidator().ValidateAsync(dto);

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
        

        var customer = await _customerService.CreateAsync(dto, userId);
        return Created("Customer Successfully Created !!", customer);
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCustomerDTO dto)
    {
        var validateResult = await new UpdateCustomerValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        var customer = await _customerService.UpdateAsync(id, dto);



        return Ok(new { message = "Customer Successfully Updated !", customer });
    }
    

    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> SoltDelete(Guid id)
    {

        await _customerService.SoftDeleteAsync(id);
        return Ok(new { message = "Customer Successfully Soft-Deleted !" });

    }


    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> Recover(Guid id)
    {
        await _customerService.RecoverAsync(id);
        return Ok(new { message = "Customer Successfully Recovered !" });

    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _customerService.RemoveAsync(id);
        return Ok(new { message = "Customer Successfully Deleted !" });
    }
}
