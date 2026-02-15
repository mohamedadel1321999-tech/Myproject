using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Entites.Cart
{
    public class CustomerCart
    {
        public string BuyerId { get; set; }
        public List<CartItem> Items { get; set; } = new();

        public CustomerCart(string buyerId)
        {
            BuyerId = buyerId;
        }
    }


}
