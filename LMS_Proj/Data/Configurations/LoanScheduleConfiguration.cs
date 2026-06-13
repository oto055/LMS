using LMS_Proj.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS_Proj.Data.Configurations
{
    public class LoanScheduleConfiguration : IEntityTypeConfiguration<LoanSchedule>
    {
        public void Configure(EntityTypeBuilder<LoanSchedule> builder)
        { 
            builder.HasKey(ls => ls.Id);
            builder.Property(ls => ls.PrincipalAmount).HasColumnType("decimal(18,2)");
            builder.Property(ls => ls.InterestAmount).HasColumnType("decimal(18,2)");
            builder.Property(ls => ls.TotalInstallment).HasColumnType("decimal(18,2)");
            builder.Property(ls => ls.PaidAmount).HasColumnType("decimal(18,2)");
            builder.Property(ls => ls.PenaltyAmount).HasColumnType("decimal(18,2)");
            builder.Property(ls => ls.RemainingBalance).HasColumnType("decimal(18,2)");

            builder.HasOne(ls => ls.Loan)
                   .WithMany(l => l.LoanSchedules)
                   .HasForeignKey(ls => ls.LoanId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
