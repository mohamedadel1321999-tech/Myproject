using MyStoreDaL.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Implmention
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        public async Task<Order> GetByIdAsync(int id, string buyerEmail)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o=> o.ShipToAddress)
                .Include(o=>o.DeliveryMethod)
                .FirstOrDefaultAsync(x => x.Id == id && x.BuyerEmail == buyerEmail );
        }

        public async Task<Order> GetOrderByPaymentIntentIdAsync(string paymentIntentId)
        {
            if (string.IsNullOrEmpty(paymentIntentId))
                return null;

            // نفترض إن Order فيه PaymentIntentId كـ property
            return await _context.Orders
                .Include(o => o.OrderItems) // لو عايز تجيب الItems مع الـ Order
                .FirstOrDefaultAsync(o => o.PaymentIntentId == paymentIntentId);
        }

        public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string email)
        {
            return await _context.Orders
                .Where(o => o.BuyerEmail == email)
                .Include(o => o.OrderItems)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }


}
