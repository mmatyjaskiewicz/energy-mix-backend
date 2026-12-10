using EnergyMix.Api.DTOs.Responses;
using EnergyMix.Api.Interfaces;

namespace EnergyMix.Api.Services;

public class UserService(IUserRepository userRepository)
{
    public Task<bool> UserExistsAsync(string username)
    {
        return userRepository.UserExistsAsync(username);
    }

    public async Task<UserResponse?> GetUserByUsernameAsync(string username)
    {
        var user = await userRepository.GetUserByUsernameAsync(username);
        return user is null ? null : new UserResponse(user.Id, user.Username);
    }

    public async Task<UserResponse?> GetUserByIdAsync(Guid userId)
    {
        var user = await userRepository.GetUserByIdAsync(userId);
        return user is null ? null : new UserResponse(user.Id, user.Username);
    }
}
