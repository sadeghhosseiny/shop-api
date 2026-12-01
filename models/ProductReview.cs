using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ShopApi.Models;

public class ProductReview
{
  [BsonId]
  [BsonRepresentation(BsonType.ObjectId)]
  public string? Id { get; set; }

  [BsonElement("productId")]
  public int ProductId { get; set; }

  [BsonElement("userId")]
  public int UserId { get; set; }

  [BsonElement("rating")]
  public int Rating { get; set; } // مثلاً ۱ تا ۵

  [BsonElement("comment")]
  public string Comment { get; set; } = string.Empty;

  [BsonElement("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

  [BsonElement("replies")]
  public List<ReviewReply> Replies { get; set; } = new();
}

public class ReviewReply
{
  [BsonElement("userId")]
  public int UserId { get; set; }

  [BsonElement("message")]
  public string Message { get; set; } = string.Empty;

  [BsonElement("createdAt")]
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}