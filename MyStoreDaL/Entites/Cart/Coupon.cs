using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Entites.Cart
{
    public class Coupon
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal? AmountOff { get; set; }
        public decimal? PercentOff { get; set; }

        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
