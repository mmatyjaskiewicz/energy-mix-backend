using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Application.Exceptions;

namespace Infrastructure.Repositories;

public class UserRepository(EnergyMixDbContext dbContext) : IUserRepository
{
    public async Task CreateUserAsync(UserEntity user)
    {
        dbContext.Users.Add(user);
        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_users_Username" })
        {
            throw new ConflictException("Username is already taken.", exception);
        }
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
