using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Implmetion
{
    using global::MyStoreBL.Services.Abstraction;
    using MyStoreDaL.Entites.Order;
    using MyStoreDaL.Repo.Abstraction;
    using System.Threading.Tasks;
    using static MyStoreDaL.Enums.Enums;

    namespace MyStoreBL.Services.Implmetion
    {
        public class PaymentService : IPaymentService
        {
            private readonly IOrderRepository _orderRepo;

            public PaymentService(IOrderRepository orderRepo)
            {
                _orderRepo = orderRepo;
            }

            public async Task<string> CreateOrUpdatePaymentIntentAsync(Order order)
            {
                if (order == null) return null;

                // هنا ممكن تضيف بوابة دفع حقيقية
                await Task.Delay(50); // محاكاة async call
                return "pi_123456789"; // PaymentIntentId مؤقت
            }

            public async Task<bool> ConfirmPaymentAsync(string paymentIntentId)
            {
                var order = await _orderRepo.GetOrderByPaymentIntentIdAsync(paymentIntentId);
                if (order == null) return false;

                // تحديث حالة الطلب
                order.Status = OrderStatus.PaymentReceived;

                await _orderRepo.SaveChangesAsync();
                return true;
            }
        }
    }

}
