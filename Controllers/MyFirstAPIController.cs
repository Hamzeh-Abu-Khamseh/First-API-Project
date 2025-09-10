using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace First_API_Project.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/MyFirstAPI")]
    [ApiController]
    public class MyFirstAPIController : ControllerBase
    {
        [HttpGet("MyName",Name ="MyName")]
        public  string GetMyName()
        {
            return "Hamzeh Abu-Khamseh";
        }

        [HttpGet("Sum/{num1}/{num2}")]
        public int SumTwoNumbers(int num1,int num2)
        {
            return num1 + num2;
        }

        [HttpGet("YourName",Name ="YourName")]
        public string GetYourName()
        {
            return "Hamzeh Abu-Khamseh";
        }

        [HttpGet("Multiply/{num1}/{num2}")]
        public int MultiplyTwoNumbers(int num1, int num2)
        {
            return num1 * num2;
        }
    }
}
