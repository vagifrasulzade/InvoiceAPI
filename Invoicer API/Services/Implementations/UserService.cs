using AutoMapper;
using Invoicer_API.Data;
using Invoicer_API.DTOs.InvoiceRowDTOs;
using Invoicer_API.DTOs.Pagination;
using Invoicer_API.DTOs.UserDTOs;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Services.Implementations;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly ITokenService _tokenService;
   

    public UserService(AppDbContext context, IMapper mapper, ITokenService tokenService)
    {
        _db = context;
        _mapper = mapper;
        _tokenService = tokenService;
    }
    //public async Task<List<InvoiceRowDTO>> GetUserInvoiceRowsAsync(Guid userId)
    //{
    //    var user = await _db.Users
    //        .Include(u => u.Invoices)
    //            .ThenInclude(i => i.Rows)
    //        .FirstOrDefaultAsync(u => u.Id == userId && u.IsDeleted != true);

    //    if (user == null)
    //        throw new NullReferenceException($"User with id {userId} not found!");

    //    var userInvoiceRows = user.Invoices
    //        .SelectMany(i => i.Rows)
    //        .Where(r => r.IsDeleted != true)
    //        .ToList();

    //    return userInvoiceRows.Select(row => _mapper.Map<InvoiceRowDTO>(row)).ToList();
    //}

    public async Task<UserDTO?> RegisterAsync(CreateUserDTO? dto)
    {
        if (dto is null) throw new ArgumentNullException(nameof(dto));
        var result = await EmailExists(dto.Email);
    
        switch (result)
        {
            case null:
                throw new ArgumentNullException(nameof(dto.Email), "There's no Email, You should enter Some Email!");
            case true:
                throw new InvalidOperationException("This Email is already in Use!");
            case false:
                var user = _mapper.Map<User>(dto);
    
                user.CreatedAt = DateTimeOffset.UtcNow;
                await _db.Users.AddAsync(user);
                await _db.SaveChangesAsync();
                
                return _mapper.Map<UserDTO>(user);
    
            default:
                throw new InvalidOperationException("Unexpected email validation result");
        }
    
    }

    public async Task<LoginResponseDTO?> LoginAsync(LoginUserDTO dto)
    {
        if(dto is null) throw new ArgumentNullException(nameof(dto));

        if (string.IsNullOrWhiteSpace(dto.Email))
            throw new ArgumentNullException(nameof(dto.Email));

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentNullException(nameof(dto.Password));

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user is null || user.IsDeleted == true || user.Password != dto.Password)
            throw new InvalidOperationException("Invalid email or password.");

        var token = _tokenService.GenerateToken(user);

        return new LoginResponseDTO
        {
            User = _mapper.Map<UserDTO>(user),
            Token = token
        };
    }

    public async Task RemoveAsync(Guid id)
    {
        var user = await CheckUserIdAsync(id);
       

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

    }

    


    public async Task ChangePasswordAsync(Guid id, ChangePasswordDTO dto)
    {
        if(dto is null) throw new ArgumentNullException(nameof(dto));

        var user = await CheckUserIdAsync(id, true); 

        if(dto.CurrentPassword != user.Password)
            throw new InvalidOperationException("The Current Password is Incorrect !!");

        if(dto.NewPassword == user.Password)
            throw new InvalidOperationException("The New Password Can't be the Same as the Current Password !!");

        user.Password = dto.NewPassword;
        await _db.SaveChangesAsync();

    }


    //public async Task<PaginationListDTO<UserDTO>> GetAllAsync(UserRequestDTO request)
    //{
    //    var users = _db.Users.Where(u => u.IsDeleted != true).AsQueryable();

    //    if (!string.IsNullOrWhiteSpace(request.Search))
    //    {
    //        users = users.Where(u => u.FirstName.Contains(request.Search)
    //            || u.LastName.Contains(request.Search)
    //            || u.Email.Contains(request.Search));
    //    }

    //    var totalCount = await users.CountAsync();

    //    var user = await users
    //        .Skip((request.Page - 1) * request.PageSize)
    //        .Take(request.PageSize)
    //        .ToListAsync();

    //    return new PaginationListDTO<UserDTO>(
    //       user.Select(user => _mapper.Map<UserDTO>(user)),
    //       new PaginationMeta(request.Page, request.PageSize, totalCount)
    //    );
    //}

    //public async Task<UserDTO?> GetAsync(string? search)
    //{
    //    var users = _db.Users.Where(u => u.IsDeleted != true);

    //    var user = await users.FirstOrDefaultAsync();
    //    if (!string.IsNullOrWhiteSpace(search))
    //    {
    //        users = users.Where(u => u.FirstName == search ||
    //                                 u.LastName == search ||
    //                                 u.Email == search);
    //    }

    //    if (user == null)
    //        return null;

    //    return _mapper.Map<UserDTO>(user);
    //}

    //public async Task<UserDTO?> GetByIdAsync(Guid id)
    //{
    //    var user = await CheckUserIdAsync(id);

    //    if (user == null)
    //        return null;

    //    return _mapper.Map<UserDTO>(user);
    //}

    //public async Task RecoverAsync(Guid id)
    //{
    //    var user = await CheckUserIdAsync(id,includeDeleted: false);
    //    if (user.IsDeleted != true)
    //        throw new InvalidOperationException("The User had not been Soft Deleted!");


    //    user.IsDeleted = false;
    //    user.DeletedAt = null;
    //    await _db.SaveChangesAsync();
    //}

    //public async Task SoftDeleteAsync(Guid id)
    //{
    //    var user = await CheckUserIdAsync(id,includeDeleted: true);


    //    if (user.IsDeleted == true)
    //        throw new InvalidOperationException("The User had already been Soft Deleted !");

    //    user.IsDeleted = true;
    //    user.DeletedAt = DateTimeOffset.UtcNow;
    //    await _db.SaveChangesAsync();
    //}

    public async Task<UserDTO?> UpdateAsync(Guid id, UpdateUserDTO dto)
    {
        var user = await CheckUserIdAsync(id);

        if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
        {
            var emailExists = await _db.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id);
            if (emailExists)
                throw new InvalidOperationException("This Email is already in Use!");
        }

        _mapper.Map(dto, user);
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();

        return _mapper.Map<UserDTO>(user);
    }


    private async Task<bool?> EmailExists(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        return await _db.Users.AnyAsync(u => u.Email == email);
    }

    private async Task<User> CheckUserIdAsync(Guid id, bool includeDeleted = false)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (user is null || (includeDeleted && user.IsDeleted.GetValueOrDefault()))
            throw new NullReferenceException($"User with id {id} not found!");

        return user;
    }



}
