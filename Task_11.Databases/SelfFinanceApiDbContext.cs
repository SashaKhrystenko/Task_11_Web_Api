using Microsoft.EntityFrameworkCore;
using System;
using Task_11.Databases.EntityConfiguretions.ApiContext;
using Task_11.Databases.Interfaces;
using Task_11.Entities;

namespace Task_11.Databases
{
    public class SelfFinanceApiDbContext : DbContext, ISelfFinanceApiDbContext
    {
        public SelfFinanceApiDbContext(DbContextOptions<SelfFinanceApiDbContext> options)
            : base(options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options), $"{nameof(options)} is null.");
            }
        }

        public DbSet<ApiClientEntity> ApiClients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ApiClientEntityConfiguration());
        }
    }
}
