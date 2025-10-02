using AutoMapper;
using Azure.Core;
using Invoicer_API.Data;
using Invoicer_API.DTOs.CustomerDTOs;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.MapperProfiles;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Services.Implementations;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    public CustomerService(AppDbContext db,IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }
    public async Task<CustomerDTO> CreateAsync(CreateCustomerDTO dto, Guid userId)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        var result = await EmailExists(dto.Email);

        switch (result)
        {
            case null:
                throw new ArgumentNullException(nameof(dto.Email), "There's no Email, You should enter Some Email!");
            case true:
                throw new InvalidOperationException("This Email is already in Use!");
            case false:
                {
                    var customer = _mapper.Map<Customer>(dto);
                    customer.UserId = userId;
                    customer.CreatedAt = DateTimeOffset.UtcNow;

                    await _db.Customers.AddAsync(customer);
                    await _db.SaveChangesAsync();

                    return _mapper.Map<CustomerDTO>(customer);
                }
            default:
                throw new Exception("Some Problems.");
        }
    }



    public async Task<PaginationListDTO<CustomerDTO>> GetAllAsync(CustomerRequestDTO request)
    {
        var customers = _db.Customers
            .Include(c => c.Invoices.Where(i => i.IsDeleted != true))
                .ThenInclude(i => i.Rows.Where(r => r.IsDeleted != true))
            .Where(u => u.IsDeleted != true)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            customers = customers.Where(u => u.Name.Contains(request.Search)
                || u.Email.Contains(request.Search)
                || u.PhoneNumber!.Contains(request.Search));
        }

        var totalCount = await customers.CountAsync();

        var customer = await customers
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PaginationListDTO<CustomerDTO>(
           customer.Select(customer => _mapper.Map<CustomerDTO>(customer)),
           new PaginationMeta(request.Page, request.PageSize, totalCount)
        );
    }

    public async Task<CustomerDTO?> GetAsync(string? search)
    {
        var customers = _db.Customers
            .Include(c => c.Invoices.Where(i => i.IsDeleted != true))
                .ThenInclude(i => i.Rows.Where(r => r.IsDeleted != true)) 
            .Where(u => u.IsDeleted != true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            customers = customers.Where(u => u.Name == search ||
                                     u.PhoneNumber == search ||
                                     u.Email == search);
        }

        var customer = await customers.FirstOrDefaultAsync();

        if (customer == null) return null;

        return _mapper.Map<CustomerDTO>(customer);
    }

    public async Task<CustomerDTO?> GetByIdAsync(Guid id)
    {
        var customer = await CheckCustomerIdAsync(id, includeInvoices: true); 
        if (customer == null) return null;
        return _mapper.Map<CustomerDTO>(customer);
    }

    public async Task RecoverAsync(Guid id)
    {
        var customer = await CheckCustomerIdAsync(id);
        if(customer.IsDeleted != true)
            throw new InvalidOperationException("The Customer had not been Soft Deleted !");
        customer.IsDeleted = false;
        customer.DeletedAt = null;
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid id)
    {
        var customer = await CheckCustomerIdAsync(id);
      
        _db.Customers.Remove(customer);
        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var customer = await CheckCustomerIdAsync(id);
        if(customer.IsDeleted == true)
            throw new InvalidOperationException("The Customer had already been Soft Deleted !");
        customer.IsDeleted = true;
        customer.DeletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();

    }

    public async Task<CustomerDTO?> UpdateAsync(Guid id, UpdateCustomerDTO dto)
    {
        var customer = await CheckCustomerIdAsync(id);

        if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != customer.Email)
        {
            var emailExists = await _db.Customers.AnyAsync(c => c.Email == dto.Email && c.Id != id);
            if (emailExists)
                throw new InvalidOperationException("This Email is already in Use!");
        }

        _mapper.Map(dto, customer);
        customer.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<CustomerDTO>(customer);
    }

    private async Task<bool?> EmailExists(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        return await _db.Customers.AnyAsync(c => c.Email == email);
    }

    private async Task<Customer> CheckCustomerIdAsync(Guid id, bool includeDeleted = false, bool includeInvoices = false)
    {
        var query = _db.Customers.AsQueryable();

        if(includeInvoices) query = query.Include(c => c.Invoices.Where(i => i.IsDeleted != true))
                            .ThenInclude(i => i.Rows.Where(r => r.IsDeleted != true));
       
        if (!includeDeleted) query = query.Where(c => c.IsDeleted != true);
        

        var customer = await query.FirstOrDefaultAsync(c => c.Id == id);    
        
        if (customer is null)
            throw new KeyNotFoundException($"Customer with id {id} not found!");

        return customer;
    }
    

}
