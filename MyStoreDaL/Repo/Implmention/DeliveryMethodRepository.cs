using Microsoft.EntityFrameworkCore;
using MyStoreDaL.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Repo.Implmention
{
    public class DeliveryMethodRepository : IDeliveryMethodRepository
    {

        private readonly AppDbContext _context;
        public DeliveryMethodRepository(AppDbContext context)
        {
            _context = context;

        }

        public async Task<List<DeliveryMethod>> GetAllAsync()
        {
            return await _context.DeliveryMethods.ToListAsync();
        }

        public async Task<DeliveryMethod> GetByIdAsync(int id)
        {
            return await _context.DeliveryMethods.FindAsync(id);
        }
    }
}
