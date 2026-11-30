using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsSearchController : ControllerBase
{
  private readonly IProductSearchService _searchService;

  public ProductsSearchController(IProductSearchService searchService)
  {
    _searchService = searchService;
  }

  [HttpGet("search")]
  public async Task<ActionResult<ProductSearchResultDto>> Search(
      [FromQuery] ProductSearchQueryDto query,
      CancellationToken ct)
  {
    var result = await _searchService.SearchAsync(query, ct);
    return Ok(result);
  }

  [HttpPost("reindex")]
  public async Task<IActionResult> Reindex(CancellationToken ct)
  {
    await _searchService.ReindexAllAsync(ct);
    return Ok(new { message = "Products reindexed successfully." });
  }
}