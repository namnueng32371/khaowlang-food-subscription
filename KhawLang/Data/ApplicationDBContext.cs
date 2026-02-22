using System;
using KhawLang.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace KhawLang.Data
{
	public class ApplicationDBContext : IdentityDbContext
	{
        

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) :base(options)
		{
	
		}

        public DbSet<SalesLeadEntity> SalesLead { get; set; }
		// for fix one to one


		// protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     modelBuilder.Entity<Customer>()
        //         .HasOne(c => c.CartInfo)
        //         .WithOne(c => c.Customer)
        //         .HasForeignKey<Cart>(c => c.CustomerID);
        //     base.OnModelCreating(modelBuilder);
        // }
        public DbSet<Meal> Meals { get; set; }
		public DbSet<Tag> Tags { get; set; }
		public DbSet<MealTag> MealTags { get; set; }
		public DbSet<Order> Orders { get; set; }
		public DbSet<OrderDetail> OrderDetails { get; set; }
		public DbSet<CartDetail> CartDetails { get; set; }
		public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<KhawLang.Models.Product> Products { get; set; }

		public DbSet<Information> Informations { get; set; }
    }
}

