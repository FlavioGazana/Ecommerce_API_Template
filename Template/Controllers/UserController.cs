using Bookz.Interfaces;
using Bookz.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Bookz.Controllers
{
    [ApiController]
    [Route("bookzapi/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public IActionResult CreateUser(UserViewModel userView)
        {
            var User = new User(userView.user_name, userView.user_email, userView.password);
            _userService.CreateUser(User);
            return Ok();
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userService.GetUsers();
            return Ok(users);
        }

        [HttpGet("login")]
        public IActionResult LoginVerify(string username, string password)
        {
            var verify = _userService.Login(username, password);
            return Ok(verify);
        }

    }
}
