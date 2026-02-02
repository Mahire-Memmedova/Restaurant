using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Restoran_task.Models;

namespace Restoran_task.DAL
{

    public class RestaurantDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Urls.ConnectionString);
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order>Orders{ get; set; }
        public DbSet<OrderItem>OrderItems{ get; set; }
        public DbSet<Menu>Menus{get;set;}
    }
}