using BrokeragePlatform.MarketSimulator.Application.Interfaces;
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
        private readonly ICalanderDayService _calanderDayService;
        public CalenderController(ICalendarApiClient calendarApiClient, ICalanderDayService calanderDayService)
        {
            _calendarApiClient = calendarApiClient;
            _calanderDayService = calanderDayService;
        }
        [HttpGet("GetYear/{year:int}")]
        public async Task<IActionResult> GetYear(int year)
        {
            var response = await _calendarApiClient.GetYearCalenderAsync(year);
            return Ok(response);
        }

        [HttpPost("Import/{year:int}")]
        public async Task<IActionResult> ImportYear(int year)
        {
            var response = await _calendarApiClient.GetYearCalenderAsync(year);

            var result = await _calanderDayService.Add(response.Data);

            if (!result)
                return BadRequest("ذخیره اطلاعات تقویم با مشکل مواجه شد.");

            return Ok("اطلاعات تقویم با موفقیت ذخیره شد.");
        }
    }
}
