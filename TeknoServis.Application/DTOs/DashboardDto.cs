
using System.Collections.Generic;

namespace TeknoServis.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalCustomers { get; set; }

        public int TotalDevices { get; set; }

        public int PendingRequests { get; set; }

        public int InProgressRequests { get; set; }

        public int CompletedRequests { get; set; }

        public List<ServiceRequestDto> RecentRequests { get; set; } = new();
    }
}
