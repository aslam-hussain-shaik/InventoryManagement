namespace Inventory.Api.Models
{
    public class ApiError
    {
        public string TraceId { get; set; } = null!;
        public int Status { get; set; }
        public string Error { get; set; } = null!;
        public string? Message { get; set; }
    }
}
