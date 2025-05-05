using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task_11.Entities;

namespace Task_11.Databases.EntityConfiguretions
{
    public class IncomeEntityConfiguretion : IEntityTypeConfiguration<IncomeEntity>
    {
        public void Configure(EntityTypeBuilder<IncomeEntity> builder)
        {
            builder
                .HasKey(income => income.Id)
            ;

            builder
                .Property(income => income.Date)
                .IsRequired()
            ;

            builder
                .Property(income => income.Category)
                .IsRequired()
            ;

            builder
                .Property(income => income.Amount)
                .IsRequired()
            ;

            builder
                .HasOne(income => income.Category)
                .WithMany(category => category.Incomes)
                .HasForeignKey(income => income.IncomeCategory)
                .OnDelete(DeleteBehavior.SetNull)
            ;
        }
    }
}
