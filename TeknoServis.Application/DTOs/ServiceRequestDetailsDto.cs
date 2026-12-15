
using System;
using System.Collections.Generic;

namespace TeknoServis.Application.DTOs
{
    public class ServiceRequestDetailsDto
    {
        public int Id { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        public string DeviceName { get; set; }
        public string SerialNumber { get; set; }

        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public List<ServiceTransactionDto> Transactions { get; set; }
            = new List<ServiceTransactionDto>();
    }
}
