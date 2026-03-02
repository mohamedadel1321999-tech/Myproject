
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyStoreBL.Services.Abstraction;
using MyStoreBL.Services.Implmetion;
using MyStoreDaL.Data.SeedData;
using MyStoreDaL.DataBase;
using MyStoreDaL.Entites;
using MyStoreDaL.Helper;
using MyStoreDaL.Hup;
using MyStoreDaL.Repo.Abstraction;
using MyStoreDaL.Repo.Implmention;
using StackExchange.Redis;
using Stripe;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Myproject
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders(); // يمسح كل الـ Providers
            builder.Logging.AddConsole();     // يكتب اللوج في Console بدل Event Log

            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                policy =>
                {
                    policy.WithOrigins("https://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials(); // Authentication cookies
                });
            });

            //  pipeline



            // Add services to the container.
           

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Mano")));

            // Get your key from appsettings.json
            StripeConfiguration.ApiKey = builder.Configuration.GetSection("StripeSettings")["SecretKey"];



            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>();

            builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {options.JsonSerializerOptions.Converters
            .Add(new JsonStringEnumConverter());
    });


          

            builder.Services.AddScoped<IAccountRepo, AccountRepo>();
            builder.Services.AddScoped<IAccountService, AccountService>();


            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, MyStoreBL.Services.Implmetion.ProductService>();

            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICartService, CartService>();

            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, MyStoreBL.Services.Implmetion.OrderService>();

            builder.Services.AddScoped<IPaymentService, PaymentService>();

            builder.Services.AddScoped<IDeliveryMethodRepository, DeliveryMethodRepository>();

            builder.Services.AddScoped<ICouponRepository, CouponRepository>();
            builder.Services.AddScoped<ICouponService, MyStoreBL.Services.Implmetion.CouponService>();



            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configuration = ConfigurationOptions.Parse(
                    builder.Configuration.GetConnectionString("Redis"),
                    true
                );

                return ConnectionMultiplexer.Connect(configuration);
            });
            builder.Services.AddSingleton<Microsoft.AspNetCore.SignalR.IUserIdProvider, EmailUserIdProvider>();

            builder.Services.AddSignalR();

            var app = builder.Build();


            

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors(MyAllowSpecificOrigins);
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapHub<NotificationHub>("/hub/notifications");

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await SeedData.SeedProducts(context);
            await SeedData.SeedDeliveryMethods(context);


            app.MapControllers();

            app.Run();
        }
    }
}
