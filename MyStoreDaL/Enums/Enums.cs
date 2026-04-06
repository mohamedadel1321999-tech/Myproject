using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Enums
{
    public class Enums
    {
        public enum ProductSortOption
        {
            Default = 0,     
            Alphabetical,     
            PriceLowToHigh,   
            PriceHighToLow   
        }
        public enum OrderStatus
        {
            Pending = 0,
            PaymentReceived = 1,
            PaymentFailed = 2,
            Shipped = 3,
            Delivered = 4,
            Cancelled = 5
        }
    }
}
