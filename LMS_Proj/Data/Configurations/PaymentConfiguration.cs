using LMS_Proj.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS_Proj.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Amount).HasColumnType("decimal(18,2)");

            builder.HasOne(p => p.Loan)
                   .WithMany(l => l.Payments)
                   .HasForeignKey(p => p.LoanId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
