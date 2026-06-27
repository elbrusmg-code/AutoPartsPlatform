using AutoParts.Api.Common.Models;
using AutoParts.Business.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoParts.Api.Common.Extensions;

public static class ControllerResultExtensions
{
    public static IActionResult ToActionResult<T>(this ServiceResult<T> result, ControllerBase controller)
    {
        if (result.Succeeded)
            return controller.Ok(result.Data);

        return controller.BadRequest(CreateErrorResponse(result, controller));
    }

    public static IActionResult ToActionResult(this ServiceResult result, ControllerBase controller)
    {
        if (result.Succeeded)
            return controller.Ok(result);

        return controller.BadRequest(CreateErrorResponse(result, controller));
    }

    private static ApiErrorResponse CreateErrorResponse(ServiceResult result, ControllerBase controller)
    {
        return new ApiErrorResponse
        {
            Message = result.Errors.FirstOrDefault() ?? "The request could not be completed.",
            ErrorCode = "business_error",
            TraceId = controller.HttpContext.TraceIdentifier,
            CorrelationId = controller.HttpContext.Items["CorrelationId"]?.ToString(),
            Errors = result.Errors.Count > 0
                ? new Dictionary<string, string[]> { ["General"] = result.Errors.ToArray() }
                : null
        };
    }
}
