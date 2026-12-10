using EnergyMix.Api.Entities;

namespace EnergyMix.Api.Interfaces;

public interface IUserRepository
{
    public Task CreateUserAsync(UserEntity user);
    public Task<UserEntity?> GetUserByUsernameAsync(string username);
    public Task<UserEntity?> GetUserByIdAsync(Guid userId);
    public Task<bool> UserExistsAsync(string username);
}
