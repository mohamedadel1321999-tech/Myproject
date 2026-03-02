
using MyStoreDaL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MyStoreDaL.Enums.Enums;

namespace MyStoreDaL.Entites.Order
{
    public class Order
    {
        public int Id { get; set; }

        public string BuyerEmail { get; set; }

        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;

        public List<OrderItem> OrderItems { get; set; } = new();

        public decimal Subtotal { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public ShippingAddress ShipToAddress { get; set; }
        public string PaymentIntentId { get; set; }

        public decimal ShippingPrice { get; set; }
        public int? DeliveryMethodId { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; }

        public decimal Discount { get; set; }
        public decimal Total => Subtotal + Discount - ShippingPrice;
    }

}
