
using TeknoServis.Domain.Common;
using TeknoServis.Domain.Enums;

namespace TeknoServis.Domain.Entities
{
    public class ServiceRequest : BaseEntity
    {
        
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int DeviceId { get; set; }
        public Device Device { get; set; } = null!;

        public string Description { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public decimal TotalPrice { get; set; }

        public ServiceStatus Status { get; set; }
    }
}
