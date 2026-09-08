using DotNet_Template_31.DTOs;
using DotNet_Template_31.Models;

namespace DotNet_Template_31.Repistories.Interfaces
{
    public interface IUserRepistory
    {
        public Task<User> CreateUser(User newUser);
        public Task<List<User>> GetAll();
        public Task<User> Login(UserLoginRequestDto user);
    }
}
