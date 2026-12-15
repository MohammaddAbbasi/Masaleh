using Api.Extensions;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AdminUserDto>>> GetAll(CancellationToken ct)
    {
        List<AdminUserDto> users = await _userService.GetAllAsync(ct);
        return Ok(users);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateUserStatusRequestDto request, CancellationToken ct)
    {
        int? currentAdminId = User.GetUserId();
        if (!currentAdminId.HasValue)
        {
            return Unauthorized();
        }

        ServiceResult result = await _userService.UpdateStatusAsync(id, currentAdminId.Value, request.IsActive, ct);
        return this.ToActionResult(result);
    }
}
