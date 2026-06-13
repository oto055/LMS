namespace LMS_Proj.DTOs.Requests
{
    public class CustomerRequest
    {
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string PersonalNumber { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int CreditScore { get; set; }
    }
}
