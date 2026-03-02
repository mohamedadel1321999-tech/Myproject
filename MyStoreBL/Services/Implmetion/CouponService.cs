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
    public class CouponService : ICouponService

    {
        private readonly ICouponRepository _couponRepository;
        public CouponService(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }
        public async Task<Coupon> ValidateCouponAsync(string code)
        {
            var coupoun = await _couponRepository.GetCouponByCodeAsync(code);
            if (coupoun == null || !coupoun.IsActive || coupoun.ExpiryDate < DateTime.Today)
                return null;

            return coupoun;
        }
    }
}
