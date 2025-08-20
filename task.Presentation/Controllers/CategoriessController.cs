using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using task.Application.Services;
using task.Domain.Models;

namespace task.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriessController : ControllerBase
    {
        private readonly CategoryService _categoryservice;

        public CategoriessController(CategoryService categoryService)
        {
            _categoryservice = categoryService;
        }

        [HttpGet("getalldata")]

        public ActionResult GetAll()
        {
            var data = _categoryservice.GetAll();
            return Ok(data);
        }

        [HttpGet("getbyid")]

        public ActionResult GetById(int id)
        {
            var data = _categoryservice.GetById(id);
            return Ok(data);
        }

        [HttpPost("adddata")]

        public ActionResult Add(Categories cate)
        {
            _categoryservice.Add(cate);
            _categoryservice.Save();
            return Ok("data added !");
        }

        [HttpPut("updatedata")]

        public ActionResult Update(Categories cate)

        {
            _categoryservice.Update(cate);
            _categoryservice.Save();
            return Ok("data updated.");
        }

        [HttpDelete("deletedata")]

        public ActionResult Delete(int id)
        {
            _categoryservice.Delete(id);
            _categoryservice.Save();
            return Ok("data deleted !");
        }



    }
}
