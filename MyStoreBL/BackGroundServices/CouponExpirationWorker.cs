using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyStoreDaL.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace MyStoreBL.BackGroundServices
{
    public class CouponExpirationWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CouponExpirationWorker> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromHours(24);

        public CouponExpirationWorker(IServiceProvider serviceProvider , ILogger<CouponExpirationWorker> logger )
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Coupon Cleanup Worker running at: {time}", DateTimeOffset.Now);
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var expiredCoupons = await context.Coupons
                        .Where(c => c.IsActive && c.ExpiryDate < DateTime.Now)
                        .ToListAsync();

                    if (expiredCoupons.Any())
                    {
                        foreach (var coupon in expiredCoupons)
                        {
                            coupon.IsActive = false;
                            _logger.LogInformation("Deactivated expired coupon: {name}", coupon.Name);
                        }

                        await context.SaveChangesAsync();
                    }
                }
                await Task.Delay(_checkInterval, stoppingToken);
            }
            
        }
    }
}
