using WebApplication1.Model;
using WebApplication1.Repo;

namespace WebApplication1.Services
{
    public interface IUserService
    {
        //public User GetbyId(int id);
        public Task<Users> CreateUser(Users user);

        public Task<List<Users>> GetAll();
        //public IEnumerable<User> GetUsers();

    }
}
