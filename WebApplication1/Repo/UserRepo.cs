using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Repo
{
    public class UserRepo : IUserRepo
    {
        //we will use Dbcontext to store the data in the database

        private readonly ApplicationDbContext _context;
        public UserRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        //private List<Users> _users = new List<Users>();

        //public Users GetById(int id)
        //{
        //    var user = _users.FirstOrDefault(x => x.Id == id);
        //    return user;
        //}

        public async Task<Users> CreateUser(Users user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;

        }

        public async Task<List<Users>> GetAll()
        {
            return await _context.Users.ToListAsync();

            //foreach (var user in users) 
            //{
            //    Console.WriteLine($"User ID: {user.Id}, Name: {user.Name}");
            //}
            //return users;
        }
        //public IEnumerable<Users> GetUsers()
        //{
        //    return _users;
        //}
    }
}
