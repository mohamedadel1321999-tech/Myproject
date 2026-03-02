using MyStoreDaL.Entites.Order;
using MyStoreDaL.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MyStore.Shared.DTO;

namespace MyStoreBL.Services.Abstraction
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(string buyerEmail, string basketId, ShippingAddress ShippingAddress);
        Task<Order> GetByIdAsync(int id, string buyerEmail);
        Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail);
    }

}
