using BrokeragePlatform.SharedPresentation.Wrappers;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.OMS.Api.Extensions;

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

    public static IActionResult ToActionResult<T>(
    this global::BrokeragePlatform.SharedApplication.Wrappers.Result<T> result)
    {
        return new ObjectResult(result)
        {
            StatusCode = (int)result.Status
        };
    }

}
