using ShopApi.Models;

namespace ShopApi.Services;

public interface IReviewService
{
  Task<List<ProductReview>> GetByProductIdAsync(int productId);
  Task<ProductReview?> GetByIdAsync(string id);
  Task<ProductReview> CreateAsync(ProductReview review);
  Task<bool> DeleteAsync(string id);
}