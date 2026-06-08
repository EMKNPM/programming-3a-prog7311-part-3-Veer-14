namespace GLMS_App.DTOs
{
    public class ContractDto
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public ClientDto? Client { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? Status { get; set; }

        public string? ServiceLevel { get; set; }

        public string? FilePath { get; set; }
        public List<ServiceRequestDto>? ServiceRequests { get; set; }
    }
}