using Microsoft.EntityFrameworkCore;
using MyWebApplication.Models;
using MyWebApplication.Models.Requests;
using MyWebApplication.Models.Users;

namespace MyWebApplication.Repositories;

public class UserRepository
{
    private ApplicationDbContext _dbContext;
    public UserRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserModel> GetUser(uint id)
    {
        return await _dbContext
            .Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<UserModel> GetUserByEmail(string email)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Login == email);
    }

    public async Task<List<UserModel>> GetAllUsers()
    {
        return await _dbContext
            .Users
            .Include(u => u.Role)
            .ToListAsync();
    }

    public async Task<UserModel> AddUser(UserModel model)
    {
        var user = await _dbContext.Users.AddAsync(model);
        await _dbContext.SaveChangesAsync();
        return user.Entity;
    }

    public async Task<UserModel> UpdateUser(UserModel model)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == model.Id);
        user = model;
        await _dbContext.SaveChangesAsync();
        return user;
    }

    public async Task DeleteUser(uint Id)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == Id);
        _dbContext.Users.Remove(user);
        _dbContext.SaveChangesAsync();
    }
}