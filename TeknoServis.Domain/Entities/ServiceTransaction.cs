
using TeknoServis.Domain.Common;

namespace TeknoServis.Domain.Entities
{
    public class ServiceTransaction : BaseEntity
    {
        public int ServiceRequestId { get; set; }

        public ServiceRequest ServiceRequest { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? PreviousStatus { get; set; }

        public string? NewStatus { get; set; }
    }
}
