using WebApplication1.Model;
using WebApplication1.Repo;
using WebApplication1.Exceptions;

namespace WebApplication1.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _user;

        public UserService(IUserRepo user)
        {
            _user = user;
        }
        //public User GetbyId(int id)
        //{
        //    var user = _user.GetById(id);
        //    if (user == null)
        //    {
        //        throw new NotFoundException("User not found");
        //    }
        //    return user;
        //}
        public async Task<Users> CreateUser(Users user)
        {
            return await _user.CreateUser(user);
        }

        public async Task<List<Users>> GetAll()
        {
            return await _user.GetAll();
        }
        //public IEnumerable<User> GetUsers()
        //{
        //    return _user.GetUsers();
        //}
    }
}
