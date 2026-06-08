namespace GLMS_App.DTOs
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }

        public int ContractId { get; set; }

        public string? Description { get; set; }

        public decimal? Cost { get; set; }

        public string? Status { get; set; }

        public decimal? CostZAR { get; set; }

        
        public ContractDto? Contract { get; set; }
    }
}