using AuthCore.Application.Abstractions.Services;
using AuthCore.Application.Dtos;
using AuthCore.Domain.Entities;
using AuthCore.Domain.Helpers;
using AuthCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthCore.Infrastructure.Services;

public sealed class UserService : IUserService
{
    private readonly AuthCoreDbContext _dbContext;

    public UserService(AuthCoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return MapToDto(user);
    }

    public async Task<IEnumerable<GetUserDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return users.Select(MapToDto);
    }

    public async Task<GetUserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken)
    {
        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = dto.Username,
            Email = dto.Email,
            CreatedBy = dto.CreatedBy,
            CreatedAtUtc = DateTime.UtcNow,
            State = TableStates.Active
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(user);
    }

    public async Task<GetUserDto?> UpdateAsync(UpdateUserDto dto, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == dto.Id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(dto.Username))
        {
            user.Username = dto.Username;
        }

        if (!string.IsNullOrEmpty(dto.Email))
        {
            user.Email = dto.Email;
        }

        user.UpdatedBy = dto.UpdatedBy;
        user.UpdatedAtUtc = DateTime.UtcNow;

        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(user);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            return false;
        }

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static GetUserDto MapToDto(User user)
    {
        return new GetUserDto(
            user.Id,
            user.Username,
            user.Email,
            user.CreatedBy,
            user.CreatedAtUtc,
            user.UpdatedBy,
            user.UpdatedAtUtc,
            user.State);
    }
}
