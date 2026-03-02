using MyStoreDaL.Entites.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Abstraction
{
    public interface ICouponRepository
    {
        Task<Coupon> GetCouponByCodeAsync(string code);
    }
}
