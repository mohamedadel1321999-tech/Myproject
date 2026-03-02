using MyStoreDaL.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Abstraction
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order> GetByIdAsync(int id , string buyerEmail );
        Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string email);
        Task<Order> GetOrderByPaymentIntentIdAsync(string paymentIntentId);
        Task SaveChangesAsync();
    }

}
