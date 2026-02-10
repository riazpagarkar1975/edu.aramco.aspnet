using edu.aramco.aspnet.api.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace edu.aramco.aspnet.api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        //[HttpGet(Name = "GetWeatherForecast")]
        //public IEnumerable<WeatherForecast> Get()
        //{
        //return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //{
        //    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //    TemperatureC = Random.Shared.Next(-20, 55),
        //    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //})
        //.ToArray();
        //}
        /// <summary>
        /// Get List of Users
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "GetUser")]
        public IEnumerable<string> Get()
        {
            return new string[] { "Riaz" ,"Ebrahim" };
        }

        [HttpPost(Name = "Add New User")]
        public ActionResult AddNewUser(CreateUserRequestModel request, CancellationToken cancellationToken)
        {
            return NoContent();
        }
    }
}
