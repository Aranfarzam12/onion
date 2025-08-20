using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using task.Application.Services;
using task.Domain.Models;

namespace task.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDossController : ControllerBase
    {
        private readonly ToDoservice _todoservice;

        public ToDossController(ToDoservice toDoservice)
        {
            _todoservice = toDoservice;
        }

        [HttpGet("getalldata")]

        public ActionResult GetAll()
        {
            var data = _todoservice.GetAll();
            return Ok(data);
        }

        [HttpGet("GetById")]

        public ActionResult GetById(int id)
        {
            var data = _todoservice.GetById(id);
            return Ok(data);
        }

        [HttpPost("AddData")]

        public ActionResult Add(ToDos todo)

        {
            _todoservice.Add(todo);
            _todoservice.Save();
            return Ok("data added.");
        }

        [HttpPut("UpdateData")]

        public ActionResult Update(ToDos todo)

        {
            _todoservice.Update(todo);
            _todoservice.Save();
            return Ok("data updated");
        }
        
        [HttpDelete("DeleteData")]

        public ActionResult Delete(int id)

        {
            _todoservice.Delete(id);
            _todoservice.Save();
            return Ok("data deleted");
        }





    }
}
