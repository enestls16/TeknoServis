
using System;
using System.Collections.Generic;

namespace TeknoServis.Application.DTOs
{
    public class CustomerDetailsDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public List<DeviceDto> Devices { get; set; } = new();
        public List<ServiceRequestDto> ServiceRequests { get; set; } = new();
    }
}
