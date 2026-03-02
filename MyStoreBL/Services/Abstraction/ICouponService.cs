using MyStoreDaL.Entites.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Abstraction
{
    public interface ICouponService
    {
        Task<Coupon> ValidateCouponAsync(string code);

    }
}
