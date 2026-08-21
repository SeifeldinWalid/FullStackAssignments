using WebApplication1.Model;
using WebApplication1.Data;

namespace WebApplication1.Repo
{
    public interface IUserRepo
    {
        //public Users GetById(int id);
        public Task<List<Users>> GetAll();
        public Task<Users> CreateUser(Users user);
        //public IEnumerable<Users> GetUsers();

    }
}
