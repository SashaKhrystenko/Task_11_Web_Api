using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task_11.Entities;

namespace Task_11.Databases.EntityConfiguretions
{
    public class ExpenseCategoryEntityConfiguretion : IEntityTypeConfiguration<ExpenseCategoryEntity>
    {
        public void Configure(EntityTypeBuilder<ExpenseCategoryEntity> builder)
        {
            builder
                .HasKey(category => category.Id)
            ;

            builder
                .Property(category => category.Name)
                .IsRequired()
            ;
        }
    }
}
