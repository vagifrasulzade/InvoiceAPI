using FluentValidation;
using Invoicer_API.DTOs.UserDTOs;
using Invoicer_API.DTOs.Validation.UserValidations;
using Invoicer_API.Services.Implementations;
using Invoicer_API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Invoicer_API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class UserController : ControllerBase
{
    private readonly IUserService _userService;


    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    //[HttpGet("[action]")]
    //public async Task<IActionResult> GetAll([FromQuery] UserRequestDTO request)
    //{
    //    var users = await _userService.GetAllAsync(request);
    //    return Ok(users);
    //}

    //[HttpGet("[action]")]
    //public async Task<IActionResult> Get([FromQuery] string? search)
    //{
    //    var users = await _userService.GetAsync(search);
    //    return Ok(users);
    //}



    //[HttpGet("[action]/{id:guid}")]
    //public async Task<IActionResult> GetById([FromRoute] Guid id)
    //{
    //    var user = await _userService.GetByIdAsync(id);


    //    return Ok(user);
    //}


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
    //[HttpGet("[action]/{id:guid}")]
    //public async Task<IActionResult> GetUserInvoiceRows([FromRoute] Guid id)
    //{
    //    var invoiceRows = await _userService.GetUserInvoiceRowsAsync(id);
    //    return Ok(new
    //    {
    //        message = "User invoice rows retrieved successfully!",
    //        data = invoiceRows,
    //        count = invoiceRows.Count
    //    });
    //}

    [HttpPost("[action]")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginUserDTO dto)
    {
        var validateResult = await new LoginUserValidator().ValidateAsync(dto);

        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);

        }

        var response = await _userService.LoginAsync(dto);
        return Ok(new { message = "User Successfully Logged In !", 
            token = response.Token,
            user = response.User 
        });
    }

    [HttpPost("[action]")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] CreateUserDTO dto)
    {
        var validateResult = await new CreateUserValidator().ValidateAsync(dto);

        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        
        var user = await _userService.RegisterAsync(dto);
        return Created("User Successfully Register !", user);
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
        var user = await _userService.UpdateAsync(id, dto);

        return Ok(new { message = "User Successfully Updated !", user });
    }


    [HttpPatch("[action]/{id:guid}")]
    public async Task<IActionResult> ChangePassword([FromRoute] Guid id, [FromBody] ChangePasswordDTO dto)
    {
        var validateResult = await new ChangePasswordValidator().ValidateAsync(dto);
        if (!validateResult.IsValid)
        {
            var errors = validateResult.Errors
                 .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
            return BadRequest(errors);
        }
        await _userService.ChangePasswordAsync(id, dto);

        return Ok(new { message = "User Password Successfully Changed !" });
    }
    [HttpDelete("[action]/{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _userService.RemoveAsync(id);
        return Ok(new { message = "User Successfully Deleted !" });
    }
    //[HttpPatch("[action]/{id:guid}")]
    //public async Task<IActionResult> SoltDelete(Guid id)
    //{

    //    await _userService.SoftDeleteAsync(id);
    //    return Ok(new { message = "User Successfully Soft-Deleted !" });

    //}


    //[HttpPatch("[action]/{id:guid}")]
    //public async Task<IActionResult> Recover(Guid id)
    //{
    //    await _userService.RecoverAsync(id);
    //    return Ok(new { message = "User Successfully Recovered !" });

    //}






}