using System.Globalization;
using Meilisearch;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.DTOs;
using ShopApi.Models;

namespace ShopApi.Services;

public class ProductSearchService : IProductSearchService
{
  private readonly MeilisearchClient _client;
  private readonly string _indexName;
  private readonly AppDbContext _db;

  public ProductSearchService(MeilisearchClient client, IConfiguration config, AppDbContext db)
  {
    _client = client;
    _db = db;
    _indexName = config["Meilisearch:IndexName"] ?? "products";
  }

  public async Task EnsureIndexConfiguredAsync(CancellationToken ct = default)
  {
    var index = _client.Index(_indexName);

    try
    {
      await index.FetchInfoAsync(ct);
    }
    catch (MeilisearchApiError ex) when (ex.Code == "index_not_found")
    {
      var createTask = await _client.CreateIndexAsync(_indexName, "id", ct);
      await _client.WaitForTaskAsync(createTask.TaskUid, cancellationToken: ct);
    }

    var filterTask = await index.UpdateFilterableAttributesAsync(
        ["categoryId", "categoryName", "price", "stock", "inStock"], ct);
    await _client.WaitForTaskAsync(filterTask.TaskUid, cancellationToken: ct);

    var sortTask = await index.UpdateSortableAttributesAsync(
        ["price", "stock", "name"], ct);
    await _client.WaitForTaskAsync(sortTask.TaskUid, cancellationToken: ct);

    var searchTask = await index.UpdateSearchableAttributesAsync(
        ["name", "categoryName"], ct);
    await _client.WaitForTaskAsync(searchTask.TaskUid, cancellationToken: ct);
  }

  public async Task UpsertProductAsync(Product product, CancellationToken ct = default)
  {
    Product? target = product;

    if (target.Category is null)
    {
      target = await _db.Products
          .AsNoTracking()
          .Include(p => p.Category)
          .FirstOrDefaultAsync(p => p.Id == product.Id, ct);
    }

    if (target is null)
    {
      await DeleteProductAsync(product.Id, ct);
      return;
    }

    var doc = MapToDocument(target);
    var index = _client.Index(_indexName);
    var task = await index.AddDocumentsAsync(new[] { doc }, "id", ct);
    await _client.WaitForTaskAsync(task.TaskUid, cancellationToken: ct);
  }

  public async Task UpsertProductsAsync(IEnumerable<Product> products, CancellationToken ct = default)
  {
    var docs = products.Select(MapToDocument).ToList();
    if (docs.Count == 0)
      return;

    var index = _client.Index(_indexName);
    var task = await index.AddDocumentsAsync(docs, "id", ct);
    await _client.WaitForTaskAsync(task.TaskUid, cancellationToken: ct);
  }

  public async Task ReindexAllAsync(CancellationToken ct = default)
  {
    var products = await _db.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .ToListAsync(ct);

    await UpsertProductsAsync(products, ct);
  }

  public async Task DeleteProductAsync(int productId, CancellationToken ct = default)
  {
    var index = _client.Index(_indexName);
    var task = await index.DeleteOneDocumentAsync(productId, ct);
    await _client.WaitForTaskAsync(task.TaskUid, cancellationToken: ct);
  }

  public async Task<ProductSearchResultDto> SearchAsync(ProductSearchQueryDto query, CancellationToken ct = default)
  {
    var page = query.Page < 1 ? 1 : query.Page;
    var pageSize = query.PageSize is < 1 or > 100 ? 12 : query.PageSize;

    var filters = new List<string>();

    if (query.CategoryId.HasValue)
      filters.Add($"categoryId = {query.CategoryId.Value}");

    if (query.MinPrice.HasValue)
      filters.Add($"price >= {query.MinPrice.Value.ToString(CultureInfo.InvariantCulture)}");

    if (query.MaxPrice.HasValue)
      filters.Add($"price <= {query.MaxPrice.Value.ToString(CultureInfo.InvariantCulture)}");

    if (query.OnlyInStock == true)
      filters.Add("inStock = true");

    var searchQuery = new SearchQuery
    {
      Filter = filters.Count > 0 ? string.Join(" AND ", filters) : null,
      Sort = query.SortBy switch
      {
        "price_asc" => ["price:asc"],
        "price_desc" => ["price:desc"],
        "stock_desc" => ["stock:desc"],
        _ => null
      },
      Limit = pageSize,
      Offset = (page - 1) * pageSize
    };

    var index = _client.Index(_indexName);
    var result = await index.SearchAsync<ProductSearchDocument>(query.Q ?? string.Empty, searchQuery, ct);

    var items = result.Hits.ToList();

    return new ProductSearchResultDto
    {
      Items = items,
      TotalHits = items.Count,
      Page = page,
      PageSize = pageSize
    };
  }

  private static ProductSearchDocument MapToDocument(Product p) => new()
  {
    Id = p.Id,
    Name = p.Name,
    CategoryId = p.CategoryId,
    CategoryName = p.Category?.Name ?? string.Empty,
    Price = p.Price,
    Stock = p.Stock
  };
}