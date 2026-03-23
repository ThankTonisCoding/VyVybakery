using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VyVyStore.Data;
using VyVyStore.Models;

namespace VyVyStore.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Order order, List<OrderDetail> details);
        Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
    }

    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(Order order, List<OrderDetail> details)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var detail in details)
                {
                    detail.OrderID = order.OrderID;
                    _context.OrderDetails.Add(detail);
                }
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Where(o => o.UserID == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
