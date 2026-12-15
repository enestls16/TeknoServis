using System;
using System.Collections.Generic;
using System.Text;


namespace TeknoServis.Application.DTOs
{
    public class DeviceDto
    {
        public int Id { get; set; }

        public string Brand { get; set; }

        public string Model { get; set; }

        public string SerialNumber { get; set; }

        public string ProblemDescription { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
    }
}

