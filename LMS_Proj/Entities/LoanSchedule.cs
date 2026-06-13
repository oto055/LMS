namespace LMS_Proj.Entities
{
    public class LoanSchedule
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;
        public int DueMonth { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal TotalInstallment { get; set; } // PMT
        public decimal PaidAmount { get; set; } = 0;
        public decimal PenaltyAmount { get; set; } = 0;
        public decimal RemainingBalance { get; set; }
        public bool IsPaid { get; set; } = false;

    }
}
