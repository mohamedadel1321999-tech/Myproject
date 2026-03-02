using MyStoreDaL.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Abstraction
{
    public interface IDeliveryMethodRepository
    {
        Task<DeliveryMethod> GetByIdAsync(int id);
        Task<List<DeliveryMethod>> GetAllAsync();

    }
}
