using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Step6.Filters;
using Step6.MOdels;

namespace Step6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {

        //[CustomActionFilter]
        public EmployeeController()
        {
            Console.WriteLine("Constructor!!!!");
        }


        //madan@misard.com

        [LoggingActionFitler]
        [ValidationEmailFilter]
        [HttpGet]
        [Route("GetEmployees")]
        public IActionResult GetEmployees()
        {
            Console.WriteLine($"In Action Method At: {DateTime.Now}");
            return Ok("Employee Details");
        }





        [HttpPost]
        [Route("CreateEmployee")]
        public IActionResult CreateEmployee([FromBody] Employee employee)
        {
            return Ok("Succcessfully added");
        }


    }
}
