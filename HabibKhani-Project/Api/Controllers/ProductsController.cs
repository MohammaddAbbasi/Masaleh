using Api.Extensions;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ProductSummaryDto>>> Search([FromQuery] ProductQueryDto query, CancellationToken ct)
    {
        if (query.IncludeInactive && !User.IsAdmin())
        {
            query.IncludeInactive = false;
        }

        PagedResult<ProductSummaryDto> result = await _productService.SearchAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        ServiceResult<ProductDetailDto> result = await _productService.GetByIdAsync(id, User.IsAdmin(), ct);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:int}/related")]
    [AllowAnonymous]
    public async Task<ActionResult<List<ProductSummaryDto>>> GetRelated(int id, [FromQuery] int count = 4, CancellationToken ct = default)
    {
        List<ProductSummaryDto> related = await _productService.GetRelatedAsync(id, count, ct);
        return Ok(related);
    }

    [HttpGet("compare")]
    [AllowAnonymous]
    public async Task<ActionResult<List<ProductDetailDto>>> Compare([FromQuery] string? ids, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(ids))
        {
            return Ok(new List<ProductDetailDto>());
        }

        List<int> parsed = new();
        foreach (string part in ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (int.TryParse(part, out int id))
            {
                parsed.Add(id);
            }
        }

        List<ProductDetailDto> result = await _productService.CompareAsync(parsed, ct);
        return Ok(result);
    }

    [HttpGet("brands")]
    [AllowAnonymous]
    public async Task<ActionResult<List<string>>> GetBrands(CancellationToken ct)
    {
        List<string> brands = await _productService.GetBrandsAsync(ct);
        return Ok(brands);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] SaveProductRequestDto request, CancellationToken ct)
    {
        ServiceResult<ProductDetailDto> result = await _productService.CreateAsync(request, ct);
        return this.ToActionResult(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveProductRequestDto request, CancellationToken ct)
    {
        ServiceResult<ProductDetailDto> result = await _productService.UpdateAsync(id, request, ct);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/inventory")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateInventory(int id, [FromBody] UpdateInventoryRequestDto request, CancellationToken ct)
    {
        ServiceResult<ProductSummaryDto> result = await _productService.UpdateInventoryAsync(id, request, ct);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        ServiceResult result = await _productService.DeleteAsync(id, ct);
        return this.ToActionResult(result);
    }
}
