using DotNet_Template_31.DTOs;
using DotNet_Template_31.Models;

namespace DotNet_Template_31.Services.Interfaces
{
    public interface IUserService
    {
        public Task<string?> Login(UserLoginRequestDto request);
        public Task Register(CreateUserRequestDto request);
        public Task<List<User>> GetAll();

    }
}
