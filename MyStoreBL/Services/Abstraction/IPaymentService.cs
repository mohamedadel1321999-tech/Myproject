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
        // ينشئ أو يحدث PaymentIntent للطلب
        Task<string> CreateOrUpdatePaymentIntentAsync(Order order);

        // يؤكد الدفع بعد ما العميل يدفع
        Task<bool> ConfirmPaymentAsync(string paymentIntentId);
    }

}
