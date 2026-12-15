    using System;
    using System.Collections.Generic;
    using System.Text;


    namespace TeknoServis.Application.DTOs
    {
        public class ServiceRequestDto
        {
            public int Id { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }
            public string CustomerName { get; set; }

            public int DeviceId { get; set; }
            public string DeviceName { get; set; }

            public string Description { get; set; }

            public DateTime CreatedDate { get; set; }

            public decimal TotalPrice { get; set; }

            public string Status { get; set; }
        }
    }
