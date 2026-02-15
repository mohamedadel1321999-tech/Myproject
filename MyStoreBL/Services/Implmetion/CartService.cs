using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Cart;
using MyStoreDaL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Implmetion
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;

        public CartService(ICartRepository cartRepo)
        {
            _cartRepo = cartRepo;
        }

        public Task<CustomerCart> GetCartAsync(string id)
            => _cartRepo.GetCartAsync(id);

        public Task<CustomerCart> UpdateCartAsync(CustomerCart cart)
            => _cartRepo.UpdateCartAsync(cart);

        public Task<bool> DeleteCartAsync(string buyerId)
            => _cartRepo.DeleteCartAsync(buyerId);
    }

}
