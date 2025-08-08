using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Task_11.Entities;

namespace Task_11.Databases.Interfaces
{
    public interface ISelfFinanceApiDbContext
    {
        public DbSet<ApiClientEntity> ApiClients { get; set; }
        public DatabaseFacade Database { get; }
        public int SaveChanges();
    }
}
