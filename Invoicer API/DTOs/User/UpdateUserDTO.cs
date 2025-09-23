﻿﻿using System.ComponentModel.DataAnnotations;

namespace Invoicer_API.DTOs.User;

public class UpdateUserDTO
{
    
    public string? FirstName { get; set; } = string.Empty;
  
    public string? LastName { get; set; } = string.Empty;
    
    public string? Email { get; set; } = string.Empty;
    
    
    public string? Password { get; set; } = string.Empty;
    
    public string? Address { get; set; } = string.Empty;
    
   
    public string? PhoneNumber { get; set; } = string.Empty;
}
