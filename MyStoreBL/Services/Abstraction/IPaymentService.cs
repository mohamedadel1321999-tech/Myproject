using MyStoreDaL.Entites.Cart;
using MyStoreDaL.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Abstraction
{
   
        public interface IPaymentService
        {


            Task<Order> UpdateOrderPaymentSucceeded(string paymentIntentId);
            Task<CustomerCart> CreateOrUpdatePaymentIntent(string Cartid);

            Task<bool> ConfirmPaymentAsync(string paymentIntentId);
        }
    }


