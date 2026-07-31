using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using BoilerplateBanHang.Authorization.Roles;
using BoilerplateBanHang.Authorization.Users;
using BoilerplateBanHang.MultiTenancy;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.EntityFrameworkCore
{
    public class BoilerplateBanHangDbContext : AbpZeroDbContext<Tenant, Role, User, BoilerplateBanHangDbContext>
    {
        /* Define a DbSet for each entity of the application */
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<MembershipTier> MembershipTiers { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }

        public BoilerplateBanHangDbContext(DbContextOptions<BoilerplateBanHangDbContext> options)
            : base(options)
        {
        }
    }
}
