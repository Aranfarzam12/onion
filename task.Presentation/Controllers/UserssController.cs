using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using task.Application.Services;
using task.Domain.Models;

namespace task.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserssController : ControllerBase
    {
        private readonly UserService _userservice;

        public UserssController(UserService userService)
        {
            _userservice = userService;
        }

        [HttpGet("GetAll")]

        public ActionResult GetAll()
        {
            var data = _userservice.GetAll();

            return Ok(data);
        }

        [HttpGet("GetDataById")]

        public ActionResult GetById(int id)
        {
            var data = _userservice.GetById(id);
            return Ok(data);
        }

        [HttpPost("AddData")]
        public ActionResult Add(Users user)
        {
            _userservice.Add(user);
            _userservice.Save();
            return Ok("data added.");
        }

        [HttpPut("updatedata")]

        public ActionResult Update(Users user)
        {
            _userservice.Update(user);
            _userservice.Save();
            return Ok("data updated");
        }

        [HttpDelete("deletedata")]

        public ActionResult Delete(int id)
        {
            _userservice.Delete(id);
            _userservice.Save();
            return Ok("data deleted");
        }
    }
}
