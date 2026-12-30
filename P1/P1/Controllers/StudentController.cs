using Microsoft.AspNetCore.Mvc;
using P1.Classes;

namespace P1.Controllers
{
    public class StudentController : Controller
    {
        [HttpPost]
        [Route("student/add")]
        public IActionResult student([FromBody] Student s)
        {
            if (ModelState.IsValid)
            {
                return Content("Student Name:" + s.Name + ",Age:" + s.Age + ",Email:" + s.Email + ",Marks:" + s.Marks);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
