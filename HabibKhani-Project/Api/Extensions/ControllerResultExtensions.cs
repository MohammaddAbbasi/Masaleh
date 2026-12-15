using CoreApp.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Extensions;

public static class ControllerResultExtensions
{
    public static IActionResult ToActionResult(this ControllerBase controller, ServiceResult result)
    {
        if (result.Succeeded)
        {
            return controller.StatusCode(result.StatusCode, new { message = result.Message ?? "عملیات با موفقیت انجام شد." });
        }

        return controller.StatusCode(result.StatusCode, new { message = result.Message ?? "خطا در انجام عملیات." });
    }

    public static IActionResult ToActionResult<T>(this ControllerBase controller, ServiceResult<T> result)
    {
        if (result.Succeeded)
        {
            return controller.StatusCode(result.StatusCode, result.Data);
        }

        return controller.StatusCode(result.StatusCode, new { message = result.Message ?? "خطا در انجام عملیات." });
    }
}
