

using Invoicer_API.DTOs.UserDTOs;

namespace Invoicer_API.Services.UserServices;

public interface IUserService
{
    Task<IEnumerable<UserDTO>> GetAllAsync(string? search);
    Task<UserDTO?> GetAsync(string? search);

    Task<UserDTO?> GetByIdAsync(Guid id);
    Task<UserDTO?> CreateAsync(CreateUserDTO dto);

    Task<UserDTO?> UpdateAsync(Guid id, UpdateUserDTO dto );

    Task<bool?> EmailExists(string? email);


    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);

    Task<bool> DeleteAsync(Guid id);

}
