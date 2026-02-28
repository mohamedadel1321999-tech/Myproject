using Microsoft.EntityFrameworkCore.Storage;
using MyStoreDaL.Entites.Cart;

using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Implmention
{
    public class CartRepository : ICartRepository
    {
        private readonly StackExchange.Redis.IDatabase _database;

        public CartRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        public async Task<CustomerCart> GetCartAsync(string id)
        {
            var data = await _database.StringGetAsync(id);

            return data.IsNullOrEmpty
                ? null
                : JsonSerializer.Deserialize<CustomerCart>(data);
        }

        public async Task<CustomerCart> UpdateCartAsync(CustomerCart cart)
        {
            // هنا لازم نستخدم cart.Id لأننا غيرنا اسم الخاصية في الـ Entity
            // وده الـ Key اللي هيتخزن بيه في Redis
            var created = await _database.StringSetAsync(
                cart.id,
                JsonSerializer.Serialize(cart),
                TimeSpan.FromDays(30)
            );

            return created ? cart : null;
        }

        public async Task<bool> DeleteCartAsync(string cartId) 
        {
            return await _database.KeyDeleteAsync(cartId);
        }


    }
}
