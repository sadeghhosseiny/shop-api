using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class CategoryService : ICategoryService
{
  private const string AllCategoriesKey = "categories_all";
  private readonly AppDbContext _context;
  private readonly IDistributedCache _cache;

  private static readonly DistributedCacheEntryOptions DefaultCacheOptions = new()
  {
    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
  };
  public CategoryService(AppDbContext context, IDistributedCache cache)
  {
    _context = context;
    _cache = cache;
  }

  public async Task<IEnumerable<Category>> GetAllAsync()
  {
    var cached = await _cache.GetStringAsync(AllCategoriesKey);
    if (!string.IsNullOrEmpty(cached))
    {
      return JsonSerializer.Deserialize<List<Category>>(cached) ?? [];
    }

    var categories = await _context.Categories
      .AsNoTracking()
      .ToListAsync();

    await _cache.SetStringAsync(
      AllCategoriesKey,
      JsonSerializer.Serialize(categories),
      DefaultCacheOptions);

    return categories;
  }

  public async Task<Category?> GetCategoryById(int id)
  {
    var cacheKey = $"category_{id}";
    var cached = await _cache.GetStringAsync(cacheKey);
    if (!string.IsNullOrEmpty(cached))
    {
      return JsonSerializer.Deserialize<Category>(cached);
    }

    var category = await _context.Categories
      .AsNoTracking()
      .FirstOrDefaultAsync(c => c.Id == id);

    if (category is not null)
    {
      await _cache.SetStringAsync(
        cacheKey,
        JsonSerializer.Serialize(category),
        DefaultCacheOptions);
    }

    return category;
  }

  public async Task<Category> AddAsync(Category category)
  {
    await _context.Categories.AddAsync(category);
    await _context.SaveChangesAsync();

    await _cache.RemoveAsync(AllCategoriesKey);

    return category;
  }
}