using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs;

public class CreateReviewDto
{
  [Required]
  public int ProductId { get; set; }

  [Range(1, 5)]
  public int Rating { get; set; }

  [Required]
  [MinLength(2)]
  public string Comment { get; set; } = string.Empty;
}