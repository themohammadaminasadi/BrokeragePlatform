using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.MarketSimulator.Api.Extensions;

public static class ResultExtension
{
    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result);

        return new ObjectResult(result)
        {
            StatusCode = (int)result.Status,
        };
    }
}
