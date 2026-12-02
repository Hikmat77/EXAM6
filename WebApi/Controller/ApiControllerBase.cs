using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Respond<T>(ApiResponse<T> response) =>
        StatusCode((int)response.StatusCode, response);
}
