using BrokeragePlatform.MarketSimulator.Application.Interfaces.ExternalServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace BrokeragePlatform.MarketSimulator.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalenderController : ControllerBase
    {
        private readonly ICalendarApiClient _calendarApiClient;
        public CalenderController(ICalendarApiClient calendarApiClient)
        {
            _calendarApiClient = calendarApiClient; 
        }
        [HttpGet("/Calender/GetYear/{year:int}")]
        public async Task<IActionResult> GetYear(int year)
        {
            var json = await _calendarApiClient.GetYearCalenderAsync(year);
            return Content(json, "application/json");

        }
    }
}
