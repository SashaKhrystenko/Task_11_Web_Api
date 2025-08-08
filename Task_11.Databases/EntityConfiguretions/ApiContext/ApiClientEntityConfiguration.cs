using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task_11.Entities;

namespace Task_11.Databases.EntityConfiguretions.ApiContext
{
    public class ApiClientEntityConfiguration : IEntityTypeConfiguration<ApiClientEntity>
    {
        public void Configure(EntityTypeBuilder<ApiClientEntity> builder)
        {
            builder.HasKey(client => client.Id);

            builder
                .Property(client => client.Name)
                .IsRequired()
            ;

            builder
                .Property(client => client.Secret)
                .IsRequired()
            ;
        }
    }
}
