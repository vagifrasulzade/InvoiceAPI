
using Invoicer_API.DTOs.User;
using Invoicer_API.DTOs.Validation;
using Invoicer_API.Models;
using Invoicer_API.Services.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService userService)
    {
        _service = userService;
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var users = await _service.GetAllAsync(search);
        return Ok(users);
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> Get([FromQuery] string? search)
    {
        var users = await _service.GetAsync(search);
        return Ok(users);
    }



    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var user = await _service.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound($"User with ID {id} not found");
        }

        return Ok(user);
    }
    //[HttpGet("[action]")]
    //public async Task<IActionResult> EmailExists([FromQuery] string? email)
    //{
    //    var exists = await _service.EmailExists(email);
    //    if (exists == null)
    //    {
    //        return NotFound("Email parameter is null");

    //    }
    //    return Ok(new { emailExists = exists });
    //}

    [HttpPost("[action]")]
    public async Task<IActionResult> Create([FromBody] CreateUserDTO dto)
    {
        var validateResult = await new CreateUserValidator().ValidateAsync(dto);

        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);

        }
        var user = await _service.CreateAsync(dto);
        return Created("User Successfully Created !!", user);
    }
    [HttpPut("[action]/{id:guid}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUserDTO dto)
    {
       var validateResult = await new UpdateUserValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        var user = await _service.UpdateAsync(id, dto);
        if (user == null)
        {
            return NotFound($"User with ID {id} not found");
        }


        return Ok("User Successfully Updated !!");

    }

    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> SoltDelete(Guid id)
    {
        await _service.SoftDeleteAsync(id);
        return Ok(new { message = "User Successfully Soft-Deleted !!" });

    }

    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> Recover(Guid id)
    {
        await _service.RecoverAsync(id);
        return Ok(new { message = "User Successfully Recovered !!" });

    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _service.DeleteAsync(id);
        return Ok(new { message = "User Successfully Deleted !!" });
    }

    

    
}