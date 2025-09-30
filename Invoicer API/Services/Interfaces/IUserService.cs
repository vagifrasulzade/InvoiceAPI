using Invoicer_API.DTOs.Pagination;
using Invoicer_API.DTOs.UserDTOs;

namespace Invoicer_API.Services.Interfaces;

public interface IUserService
{
    Task<PaginationListDTO<UserDTO>> GetAllAsync(UserRequestDTO request);
    Task<UserDTO?> GetAsync(string? search);

    Task<UserDTO?> GetByIdAsync(Guid id);
    Task<UserDTO?> CreateAsync(CreateUserDTO dto);

    Task<UserDTO?> UpdateAsync(Guid id, UpdateUserDTO dto);

    //Task<bool?> EmailExists(string? email);

    Task ChangePasswordAsync(Guid id, ChangePasswordDTO dto);
    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);

    Task RemoveAsync(Guid id);
}
