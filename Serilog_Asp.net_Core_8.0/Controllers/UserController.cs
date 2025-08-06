using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Serilog_Asp.net_Core_8._0.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController(ILogger<WeatherForecastController> _logger) : ControllerBase
    {
       
        [HttpGet(Name ="GetYourAge")]
        public string GetUserAge(DateTime dob)
        {
            if (dob == null)
            {
                var debugInfo = new { Action = "GetUserAge", Status = "Debugging" };
                _logger.LogDebug("LogDebug: Debug information: {@DebugInfo}", debugInfo);
            }
            
            else if (dob<Convert.ToDateTime("01-Jan-1900"))
            {
                _logger.LogTrace("Please given a appropriate Date of Birth");

            }
            else
            {
                _logger.LogTrace("Good! Given a appropriate Date of Birth");
            }
                return (System.DateTime.Today.Year - dob.Year).ToString() + " Years Old";
        }

        [HttpGet(Name = "GetYourAgeSecond")]
        public string GetUserAge2(DateTime dob)
        {
            if (dob == null)
            {
                var debugInfo = new { Action = "GetUserAge", Status = "Debugging" };
                _logger.LogDebug("LogDebug: Debug information: {@DebugInfo}", debugInfo);
            }

            else if (dob < Convert.ToDateTime("01-Jan-1900"))
            {
                _logger.LogTrace("Given a wrong Date of Birth");
            }
            return (System.DateTime.Today.Year - dob.Year).ToString() + " Years Old";
        }
    }
}
