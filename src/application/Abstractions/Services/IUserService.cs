using AuthCore.Application.Dtos;

namespace AuthCore.Application.Abstractions.Services;

public interface IUserService
{
    Task<GetUserDto?> GetByIdAsync(string id, CancellationToken cancellationToken);
    Task<IEnumerable<GetUserDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<GetUserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken);
    Task<GetUserDto?> UpdateAsync(UpdateUserDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken);
}
