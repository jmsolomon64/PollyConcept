using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PollyApi;

namespace MyApp.Namespace
{
    [Route("[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet(Name = "Test")]
        public TestModel Get(int count)
        {
            Console.WriteLine("Endpoint was requested!");
            return new TestModel()
            {
                AttemptNumber = count
            };
        }
    }
}
