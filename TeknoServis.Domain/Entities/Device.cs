using TeknoServis.Domain.Common;

namespace TeknoServis.Domain.Entities
{
    public class Device : BaseEntity
    {
        public string Category { get; set; } = string.Empty;

        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string ProblemDescription { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
    }
}