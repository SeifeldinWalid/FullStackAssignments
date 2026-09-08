using DotNet_Template_31.Data;
using DotNet_Template_31.DTOs;
using DotNet_Template_31.Models;
using DotNet_Template_31.Repistories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotNet_Template_31.Repistories
{
    public class UserRepistory : IUserRepistory
    {
        private ApplicationDbContext _dbContext;

        public UserRepistory(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> CreateUser(User newUser)
        {
            _dbContext.User.Add(newUser);

            await _dbContext.SaveChangesAsync();

            return newUser;
        }

        public async Task<List<User>> GetAll()
        {
            return await _dbContext.User.ToListAsync();
        }

        public async Task<User> Login(UserLoginRequestDto user)
        {
            var userFound = await _dbContext.User.FirstOrDefaultAsync(u => u.Email == user.Email);

            if (userFound is null || !BCrypt.Net.BCrypt.Verify(user.Password, userFound.PasswordHash))
                return null;

            return userFound;
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _dbContext.User.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
