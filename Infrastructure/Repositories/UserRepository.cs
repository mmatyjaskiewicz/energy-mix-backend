using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(EnergyMixDbContext dbContext) : IUserRepository
{
    public async Task CreateUserAsync(UserEntity user)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
    }

    public Task<UserEntity?> GetUserByUsernameAsync(string username)
    {
        return dbContext.Users.SingleOrDefaultAsync(user => user.Username == username);
    }

    public Task<UserEntity?> GetUserByIdAsync(Guid userId)
    {
        return dbContext.Users.SingleOrDefaultAsync(user => user.Id == userId);
    }

    public Task<bool> UserExistsAsync(string username)
    {
        return dbContext.Users.AnyAsync(user => user.Username == username);
    }
}
