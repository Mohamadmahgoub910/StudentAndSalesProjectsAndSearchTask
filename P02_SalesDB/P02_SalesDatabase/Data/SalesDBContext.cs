using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Data
{
    internal class SalesDBContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=EAGLE\\SQLEXPRESS01; Initial Catalog=SalesDatabse;" +
                "Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust " +
                "Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //////////////////////////////
            ///// Product////////////////
     
            // ProductId
            modelBuilder.Entity<Product>()
                .HasKey(p => p.ProductId);
            // Name is unicode, 50 char
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .IsUnicode(true)
                .HasMaxLength(50);
            // Price is decimal real number like 11111111111111.1111
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .IsRequired(true)
                .HasColumnType("decimal(18,4)");
            // Qty is a real num
            modelBuilder.Entity<Product>()
                .Property(p => p.Qty)
                .IsRequired(true)
                .HasColumnType("real");
            // relathisips
            modelBuilder.Entity<Product>()
                .HasMany(s=>s.Sales)
                .WithOne(p => p.Product)
                .HasForeignKey(p => p.ProductId);

            // Descriotion  is unicode, 250 char and has defaultvalue
            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .IsUnicode(true)
                .HasMaxLength(250)
                .HasDefaultValue("No description");


            //////////////////////////////////////////////
            //////Customer//////////
            // CustomerId
            modelBuilder.Entity<Customer>()
                .HasKey(c => c.CustomerId);
            // Name is 100  maxlength and unicode is req
            modelBuilder.Entity<Customer>()
                .Property(c => c.Name)
                .HasMaxLength(100)
                .IsUnicode(true);
            // Email is 80  max length isn't uicode
            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .HasMaxLength(80)
                .IsUnicode(false);
            // CreditCard number is req
            modelBuilder.Entity<Customer>()
               .Property(c => c.CreditCardNumber)
               .IsRequired(true);
            // relationships
            modelBuilder.Entity<Customer>()
                .HasMany(s => s.Sales)
                .WithOne(s => s.Customer)
                .HasForeignKey(c => c.CustomerId);


            //////////////////////////////////////////////
            //////Store//////////
            // Storid 
            modelBuilder.Entity<Store>()
                .HasKey(s => s.StoreId);
            // name is unic and has maxlength 80 
            modelBuilder.Entity<Store>()
                .Property(s=>s.Name)
                .HasMaxLength(80)
                .IsUnicode(true);

            // relationships
            modelBuilder.Entity<Store>()
                .HasMany(s => s.Sales)
                .WithOne(p => p.Store)
                .HasForeignKey(s=>s.StoreId);


            //////////////////////////////////////////////
            //////Sale//////////
            // SaleId
            modelBuilder.Entity<Sale>()
                .HasKey(s => s.SaleId);

            //date is req
            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .IsRequired(true)
                .HasDefaultValueSql("GETDATE()");

            //relationships

            //// with product 
            //modelBuilder.Entity<Product>()
            //   .HasMany(s => s.Sales)
            //   .WithOne(p => p.Product)
            //   .HasForeignKey(p => p.ProductId);

            //// with customer 
            //modelBuilder.Entity<Customer>()
            //   .HasMany(s => s.Sales)
            //   .WithOne(s => s.Customer)
            //   .HasForeignKey(c => c.CustomerId);

            //// with store
            //modelBuilder.Entity<Store>()
            //   .HasMany(s => s.Sales)
            //   .WithOne(p => p.Store)
            //   .HasForeignKey(s => s.StoreId);


        }
    }
}
