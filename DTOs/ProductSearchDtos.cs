namespace ShopApi.DTOs;

public class ProductSearchDocument
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public int CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public decimal Price { get; set; }
  public int Stock { get; set; }
  public bool InStock => Stock > 0;
}

public class ProductSearchQueryDto
{
  public string? Q { get; set; }
  public int? CategoryId { get; set; }
  public decimal? MinPrice { get; set; }
  public decimal? MaxPrice { get; set; }
  public bool? OnlyInStock { get; set; }
  public string? SortBy { get; set; } // "price_asc", "price_desc", "stock_desc"
  public int Page { get; set; } = 1;
  public int PageSize { get; set; } = 12;
}

public class ProductSearchResultDto
{
  public IReadOnlyList<ProductSearchDocument> Items { get; set; } = [];
  public long TotalHits { get; set; }
  public int Page { get; set; }
  public int PageSize { get; set; }
}