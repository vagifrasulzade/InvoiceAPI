using Invoicer_API.Data;
using Invoicer_API.DTOs.UserDTOs;
using Invoicer_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoicer_API.Services.UserServices;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext context)
    {
        _db = context;
    }

    public async Task<UserDTO?> CreateAsync(CreateUserDTO? dto)
    {
        if (dto is null) throw new ArgumentNullException(nameof(dto));
        var result = await EmailExists(dto.Email);

        switch (result)
        {
            case null:
                throw new ArgumentNullException(nameof(dto.Email), "There's no Email, You should enter Some Email !!");
            case true:
                throw new InvalidOperationException("This Email is already in Use !!");
            case false:
                var now = DateTimeOffset.UtcNow;
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Password = dto.Password,
                    Address = dto.Address,
                    PhoneNumber = dto.PhoneNumber,
                    CreatedAt = now,
                    IsDeleted = false
                };

                await _db.Users.AddAsync(user);
                await _db.SaveChangesAsync();

                return ConvertUserDTO(user);
        }


    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
            return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool?> EmailExists(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        return await _db.Users.AnyAsync(u => u.Email == email);
    }



    public async Task<IEnumerable<UserDTO>> GetAllAsync(string? search)
    {
        var users = _db.Users.Where(u => u.IsDeleted != true).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            users = users.Where(u => u.FirstName.Contains(search)
                || u.LastName.Contains(search)
                || u.Email.Contains(search));
        }

        return await users.Select(u => new UserDTO
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName
        }).ToListAsync();
    }

    public async Task<UserDTO?> GetAsync(string? search)
    {
        var users = _db.Users.Where(u => u.IsDeleted != true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            users = users.Where(u => u.FirstName == search ||
                                     u.LastName == search ||
                                     u.Email == search);
        }

        var user = await users.Select(u => new UserDTO
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName
        }).FirstOrDefaultAsync();

        return user;
    }

    public async Task<UserDTO?> GetByIdAsync(Guid id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true);

        if (user == null)
            return null;

        return ConvertUserDTO(user);
    }

    public async Task RecoverAsync(Guid id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user != null)
        {
            user.IsDeleted = false;
            user.DeletedAt = null;
            await _db.SaveChangesAsync();
        }
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user != null)
        {
            user.IsDeleted = true;
            user.DeletedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<UserDTO?> UpdateAsync(Guid id, UpdateUserDTO dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true);
        if (user == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.FirstName))
            user.FirstName = dto.FirstName;

        if (!string.IsNullOrWhiteSpace(dto.LastName))
            user.LastName = dto.LastName;

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var emailExists = await _db.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id);
            if (emailExists)
                return null;

            user.Email = dto.Email;
        }

        if (!string.IsNullOrWhiteSpace(dto.Address))
            user.Address = dto.Address;

        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            user.PhoneNumber = dto.PhoneNumber;

        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();

        return ConvertUserDTO(user);
    }

    private UserDTO ConvertUserDTO(Models.User user)
    {
        UserDTO userItem = new UserDTO
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
        return userItem;

    }



}
