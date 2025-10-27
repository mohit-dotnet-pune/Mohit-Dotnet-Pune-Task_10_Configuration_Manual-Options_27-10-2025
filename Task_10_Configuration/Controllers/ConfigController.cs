using Task_10_Configuration.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotNetAssignment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _mySettings;

        // Constructor injection of IConfiguration and IOptions<MySettings>
        public ConfigController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _mySettings = options.Value;
        }

        [HttpGet]
        public IActionResult GetConfig()
        {
            // Read values manually from appsettings.json using IConfiguration
            var manualSettings = new
            {
                ApplicationName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = _configuration.GetValue<int>("MySettings:MaxItems")
            };

            // Read values using IOptions pattern
            var optionsSettings = new
            {
                _mySettings.ApplicationName,
                _mySettings.Version,
                _mySettings.MaxItems
            };

            // Return both results
            return Ok(new
            {
                ReadManually = manualSettings,
                ReadUsingOptionsPattern = optionsSettings
            });
        }
    }
}
