using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;
using WebApplication1.Model;
using WebApplication1.Repo;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private IUserService _user;
        public UserController (IUserService user)
        {
            _user = user;
        }
        [HttpPost]
        public async Task<ActionResult> CreateUser([FromBody] Users user)
        {
            return Created($"/api/user/{user.Id}", await _user.CreateUser(user));
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            return Ok(await _user.GetAll());
        }




        //[Route("api/user/{id}")]
        //[HttpGet("{id}")]
        //public IActionResult GetById(int id)
        //{
        //    var user = _user.GetbyId(id);
        //    return Ok(user);
        //}


        //[HttpGet]
        //public ActionResult<IEnumerable<User>> GetUsers()
        //{
        //    return Ok(_user.GetUsers());
        //}
    }
}
