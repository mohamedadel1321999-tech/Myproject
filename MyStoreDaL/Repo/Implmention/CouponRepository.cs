using MyStoreDaL.Entites.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Implmention
{
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDbContext _context;
       
        public CouponRepository(AppDbContext context)
        {
            _context = context;
           
        }
        public async Task<Coupon> GetCouponByCodeAsync(string code)
        {
            return await _context.Coupons.FirstOrDefaultAsync(x => x.Name.ToLower() == code.ToLower());
        }
    }
}
