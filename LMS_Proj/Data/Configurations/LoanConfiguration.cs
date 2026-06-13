using LMS_Proj.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS_Proj.Data.Configurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.Amount).HasColumnType("decimal(18,2)");
            builder.Property(l => l.InterestRate).HasColumnType("decimal(5,2)");
            builder.Property(l => l.MonthlyPayment).HasColumnType("decimal(18,2)");
            builder.Property(l => l.Status).HasConversion<string>();

            builder.HasOne(l => l.Customer)
                   .WithMany(c => c.Loans)
                   .HasForeignKey(l => l.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
