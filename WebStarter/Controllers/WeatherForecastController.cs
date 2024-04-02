using HybirdFrameworkServices.System;
using Microsoft.AspNetCore.Mvc;
using HybirdFrameworkEntity.DbModel;

namespace WebStarter.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        private SysUserServices _sysUserServices;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, SysUserServices sysUserServices)
        {
            _logger = logger;
            _sysUserServices = sysUserServices;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            List<sysUser> sysUsers = _sysUserServices.Query();
            _logger.LogInformation("this is a hello world");
            _logger.LogInformation("this is two hello world");
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
                {
                    Date = DateTime.Now.AddDays(index),
                    TemperatureC = sysUsers.Count,
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
                .ToArray();
        }
    }
}