using Invoicer_API.DTOs.CustomerDTOs;
using Invoicer_API.DTOs.Pagination;

namespace Invoicer_API.Services.Interfaces;

public interface ICustomerService
{
    Task<PaginationListDTO<CustomerDTO>> GetAllAsync(CustomerRequestDTO requestDTO);

    Task<CustomerDTO?> GetAsync(string? search);

    Task<CustomerDTO?> GetByIdAsync(Guid id);

    
    Task<CustomerDTO> CreateAsync(CreateCustomerDTO dto, Guid userId);

    Task<CustomerDTO?> UpdateAsync(Guid id, UpdateCustomerDTO dto);

    Task SoftDeleteAsync(Guid id);

    Task RecoverAsync(Guid id);

    Task RemoveAsync(Guid id);


}
