using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductManagementSystem.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }
        public DbSet<Product> Products => Set<Product>();

        public DbSet<Item> Items => Set<Item>();

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ProductName)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(x => x.CreatedBy)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(x => x.CreatedOn)
                      .IsRequired();

                entity.Property(x => x.ModifiedBy)
                      .HasMaxLength(100);

                entity.HasMany(x => x.Items)
                      .WithOne(x => x.Product)
                      .HasForeignKey(x => x.ProductId);
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Quantity)
                      .IsRequired();
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Token)
                      .IsRequired();

                entity.Property(x => x.Username)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(x => x.Expires)
                      .IsRequired();

                entity.Property(x => x.IsRevoked)
                      .IsRequired();
            });

        }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

    }
}
