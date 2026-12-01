using MongoDB.Driver;
using ShopApi.Models;

namespace ShopApi.Services;

public class ReviewService : IReviewService
{
  private readonly IMongoCollection<ProductReview> _reviewsCollection;

  public ReviewService(IMongoCollection<ProductReview> reviewsCollection)
  {
    _reviewsCollection = reviewsCollection;
  }

  public async Task<List<ProductReview>> GetByProductIdAsync(int productId)
  {
    return await _reviewsCollection
        .Find(r => r.ProductId == productId)
        .SortByDescending(r => r.CreatedAt)
        .ToListAsync();
  }

  public async Task<ProductReview?> GetByIdAsync(string id)
  {
    return await _reviewsCollection
        .Find(r => r.Id == id)
        .FirstOrDefaultAsync();
  }

  public async Task<ProductReview> CreateAsync(ProductReview review)
  {
    review.CreatedAt = DateTime.UtcNow;
    await _reviewsCollection.InsertOneAsync(review);
    return review;
  }

  public async Task<bool> DeleteAsync(string id)
  {
    var result = await _reviewsCollection.DeleteOneAsync(r => r.Id == id);
    return result.DeletedCount > 0;
  }
}