using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesInventoryManagement
{
    public  class AppDbContext : DbContext
    {
        public DbSet<PRODUCT> Products { get; set; }

        public DbSet <SALES> Sales { get; set; }

        public DbSet <SalesDetails> SalesDetails { get; set; } 


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=SalesInventoryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");

        }

    }
}
