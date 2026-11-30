using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Services;

public interface IProductSearchService
{
  Task EnsureIndexConfiguredAsync(CancellationToken ct = default);
  Task UpsertProductAsync(Product product, CancellationToken ct = default);
  Task UpsertProductsAsync(IEnumerable<Product> products, CancellationToken ct = default);
  Task DeleteProductAsync(int productId, CancellationToken ct = default);
  Task<ProductSearchResultDto> SearchAsync(ProductSearchQueryDto query, CancellationToken ct = default);
  Task ReindexAllAsync(CancellationToken ct = default);
}