namespace LMS_Proj.DTOs.Responses
{
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PersonalNumber { get; set; } = string.Empty;
        public int CreditScore { get; set; }

    }
}
