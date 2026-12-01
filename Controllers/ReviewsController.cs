using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
  private readonly IReviewService _reviewService;

  public ReviewsController(IReviewService reviewService)
  {
    _reviewService = reviewService;
  }

  // GET: api/reviews/product/5
  [HttpGet("product/{productId:int}")]
  public async Task<ActionResult<List<ProductReview>>> GetByProductId(int productId)
  {
    var reviews = await _reviewService.GetByProductIdAsync(productId);
    return Ok(reviews);
  }

  // GET: api/reviews/{id}
  [HttpGet("{id}")]
  public async Task<ActionResult<ProductReview>> GetById(string id)
  {
    var review = await _reviewService.GetByIdAsync(id);
    if (review == null)
      return NotFound(new { message = "Review not found." });

    return Ok(review);
  }

  // POST: api/reviews
  [Authorize]
  [HttpPost]
  public async Task<ActionResult<ProductReview>> Create([FromBody] CreateReviewDto dto)
  {
    var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (!int.TryParse(userIdClaim, out var userId))
      return Unauthorized(new { message = "Invalid user token." });

    var review = new ProductReview
    {
      ProductId = dto.ProductId,
      UserId = userId,
      Rating = dto.Rating,
      Comment = dto.Comment
    };

    var created = await _reviewService.CreateAsync(review);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
  }

  // DELETE: api/reviews/{id}
  [Authorize]
  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(string id)
  {
    var deleted = await _reviewService.DeleteAsync(id);
    if (!deleted)
      return NotFound(new { message = "Review not found." });

    return NoContent();
  }
}