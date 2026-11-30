using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class OrderService : IOrderService
{
  private readonly AppDbContext _context;
  private readonly IProductSearchService _searchService;

  public OrderService(AppDbContext context, IProductSearchService searchService)
  {
    _context = context;
    _searchService = searchService;
  }

  public async Task<IEnumerable<Order>?> GetUserOrders(int userId)
  {
    var userExists = await _context.Users
        .AnyAsync(u => u.Id == userId);

    if (!userExists)
    {
      return null;
    }

    var orders = await _context.Orders
        .Where(o => o.UserId == userId)
        .ToListAsync();

    return orders;
  }

  public async Task<Order> AddOrderAsync(Order order)
  {
    await _context.Orders.AddAsync(order);
    await _context.SaveChangesAsync();
    return order;
  }

  public async Task<Order?> DeleteOrderAsync(int orderId)
  {
    var order = await _context.Orders
        .Include(o => o.OrderItems)
        .FirstOrDefaultAsync(o => o.Id == orderId);

    if (order == null)
      return null;

    var affectedProductIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();

    foreach (var item in order.OrderItems)
    {
      var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId);
      if (product != null)
      {
        product.Stock += item.Quantity;
      }
    }

    _context.Orders.Remove(order);
    await _context.SaveChangesAsync();

    foreach (var productId in affectedProductIds)
    {
      var product = await _context.Products
          .AsNoTracking()
          .Include(p => p.Category)
          .FirstOrDefaultAsync(p => p.Id == productId);

      if (product != null)
      {
        await _searchService.UpsertProductAsync(product);
      }
    }

    return order;
  }

  public async Task<OrderItem> AddOrderItemToOrderAsync(int orderId, OrderItem item)
  {
    var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
    if (order == null)
    {
      throw new KeyNotFoundException($"Order with ID {orderId} was not found.");
    }

    var product = await _context.Products
        .Include(p => p.Category)
        .FirstOrDefaultAsync(p => p.Id == item.ProductId);

    if (product == null)
    {
      throw new KeyNotFoundException($"Product with ID {item.ProductId} was not found.");
    }

    if (product.Stock < item.Quantity)
    {
      throw new InvalidOperationException($"Insufficient stock for product ID {item.ProductId}.");
    }

    product.Stock -= item.Quantity;
    item.OrderId = orderId;

    await _context.OrderItems.AddAsync(item);
    await _context.SaveChangesAsync();

    await _searchService.UpsertProductAsync(product);

    return item;
  }
}