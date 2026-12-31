using Microsoft.AspNetCore.Mvc;
using P1.Classes;
using System.Runtime.InteropServices;

namespace P1.Controllers
{
    public class EmployeeController : Controller
    {
        [Route("employee/{id}")]
        public IActionResult Index([FromRoute] int? id, [FromQuery] string? deptname, [FromHeader]int?UserId)
        {
            return Content("Employee Id:"+id+",Department Name:"+deptname+",User Id:"+UserId);
        }

        //json
        [HttpPost]
        [Route("employee/json")]
        public IActionResult Addjson([FromBody] Employee emp)
        {
            return Content("Employee Id:" + emp.Id + ",Employee Name:" + emp.Name + ",Email:" + emp.Email+",Salary:"+emp.Salary);
        }

        //form-urlencoded
        [HttpPost]
        [Route("employee/url")]
        public IActionResult Url([FromForm] Employee emp)
        {
            return Content("Employee Id:" + emp.Id + ",Employee Name:" + emp.Name + ",Email:" + emp.Email + ",Salary:" + emp.Salary);
        }

        //form-data
        [HttpPost]
        [Route("employee/form")]
        public IActionResult Form([FromForm] Employee emp)
        {
            return Content("Employee Id:" + emp.Id + ",Employee Name:" + emp.Name + ",Email:" + emp.Email + ",Salary:" + emp.Salary);
        }

        //jsonlist
        [HttpPost]
        [Route("employee/jsonlist")]
        public IActionResult Jsonlist([FromBody]List<Employee> emp)
        {
            return Ok(emp);
        }

        //formlist
        [HttpPost]
        [Route("employee/formlist")]
        public IActionResult FormList([FromForm] List<Employee> emp)
        {
            return Ok(emp);
        }
    }
}
