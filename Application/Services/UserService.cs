using Application.DTOs.Responses;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
{
    public async Task<UserResponse?> CreateUserAsync(string username, string password)
    {
        if (await userRepository.UserExistsAsync(username)) return null;

        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = passwordHasher.HashPassword(password)
        };

        await userRepository.CreateUserAsync(user);
        return new UserResponse(user.Id, user.Username);
    }

    public async Task<UserResponse?> AuthenticateAsync(string username, string password)
    {
        var user = await userRepository.GetUserByUsernameAsync(username);
        if (user is null || !passwordHasher.VerifyPassword(password, user.PasswordHash)) return null;

        return new UserResponse(user.Id, user.Username);
    }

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
