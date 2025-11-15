using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Models;
using API.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class SkuDbContext(DbContextOptions<SkuDbContext> options) : DbContext(options)
    {
        public DbSet<Owner> Owners { get; set; }
        public DbSet<SkuOwnerShip> SkuOwnerShips { get; set; }
        public DbSet<SkuHomeDto> SkuHomeView { get; set; }
        public DbSet<SkuMaterialDto> SkuMaterial { get; set; }
        public DbSet<SkuSearchDto> SkuSearch { get; set; }
        public DbSet<SkuHomeViewOutput> SkuViewOutput { get; set; }
        public DbSet<SkuInventoryDto> SkuInventory { get; set; }
        public DbSet<SkuContactDto> SkuContact { get; set; }

        public DbSet<SkuEditMaterialDto> SkuEditMaterialDtos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // configure the skueditmaterialDto as a keyless
            //entity

            modelBuilder.Entity<SkuEditMaterialDto>().HasNoKey();

            modelBuilder.Entity<SkuContactDto>().HasNoKey();

            modelBuilder.Entity<SkuOwnerShip>().HasNoKey();




            // .ToTable("SkuContactDto");




            // base.OnModelCreating(modelBuilder);
            // modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
            // modelBuilder.Entity<Owner>(entity =>
            // {
            //     entity.ToTable("OWN_tblOwner", "dbo");
            //     entity.HasKey(e => e.LogonId);
            // });

            // modelBuilder.Entity<SkuOwnerShip>(entity =>
            // {
            //     entity.ToTable("OWN_tblSKUOwnership", "dbo");
            //     entity.HasKey(e => e.Material);

            // });

            // modelBuilder.Entity<SkuHomeDto>(entity =>
            // {
            //     entity.ToView("WEB_vwSKUOwnership");
            //     entity.HasNoKey();
            // });
            //  modelBuilder.Entity<SkuHomeViewOutput>(entity =>
            // {
            //     entity.ToView("WEB_vwSKUOwnership", "dbo");
            //     entity.HasNoKey();
            // });

            modelBuilder.Entity<SkuMaterialDto>(entity =>
            {
                entity.ToView("WEB_vwSKUOwnershipProductInfo");
                entity.HasNoKey();
            });

            // modelBuilder.Entity<SkuSearchDto>(entity =>
            // {
            //     entity.ToView("");
            //     entity.HasNoKey();
            // });
        }
    }
}