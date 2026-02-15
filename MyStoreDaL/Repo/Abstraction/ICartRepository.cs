using MyStoreDaL.Entites.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Abstraction
{
    public interface ICartRepository
    {
            Task<CustomerCart> GetCartAsync(string id);
            Task<CustomerCart> UpdateCartAsync(CustomerCart cart);
            Task<bool> DeleteCartAsync(string id);
       
    }
}
