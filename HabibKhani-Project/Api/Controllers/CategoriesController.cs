using Api.Extensions;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CategoryDto>>> GetAll([FromQuery] bool includeInactive = false, CancellationToken ct = default)
    {
        bool allowInactive = includeInactive && User.IsAdmin();
        List<CategoryDto> categories = await _categoryService.GetAllAsync(allowInactive, ct);
        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        ServiceResult<CategoryDto> result = await _categoryService.GetByIdAsync(id, ct);
        if (result.Succeeded && result.Data is { IsActive: false } && !User.IsAdmin())
        {
            return NotFound(new { message = "دسته‌بندی مورد نظر یافت نشد." });
        }

        return this.ToActionResult(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] SaveCategoryRequestDto request, CancellationToken ct)
    {
        ServiceResult<CategoryDto> result = await _categoryService.CreateAsync(request, ct);
        return this.ToActionResult(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveCategoryRequestDto request, CancellationToken ct)
    {
        ServiceResult<CategoryDto> result = await _categoryService.UpdateAsync(id, request, ct);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        ServiceResult result = await _categoryService.DeleteAsync(id, ct);
        return this.ToActionResult(result);
    }
}
