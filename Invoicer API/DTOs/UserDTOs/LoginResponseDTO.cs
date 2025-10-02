namespace Invoicer_API.DTOs.UserDTOs;

public class LoginResponseDTO
{
    public required UserDTO User { get; init; }
    public required string Token { get; init; }

}
