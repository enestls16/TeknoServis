
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Infrastructure.Data;

namespace TeknoServis.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly TeknoServisDbContext _context;

        public DashboardService(TeknoServisDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardDataAsync()
        {
            var dashboard = new DashboardDto
            {
                TotalCustomers = await _context.Customers.CountAsync(),

                TotalDevices = await _context.Devices.CountAsync(),

                PendingRequests = await _context.ServiceRequests
                    .CountAsync(s => s.Status == Domain.Enums.ServiceStatus.Pending),

                InProgressRequests = await _context.ServiceRequests
                    .CountAsync(s => s.Status == Domain.Enums.ServiceStatus.InProgress),

                CompletedRequests = await _context.ServiceRequests
                    .CountAsync(s => s.Status == Domain.Enums.ServiceStatus.Completed),

                RecentRequests = await _context.ServiceRequests
                    .OrderByDescending(s => s.CreatedDate)
                    .Take(5)
                    .Select(s => new ServiceRequestDto
                    {
                        Id = s.Id,
                        CustomerId = s.CustomerId,
                        CustomerName = s.Customer.FirstName + " " + s.Customer.LastName,
                        DeviceId = s.DeviceId,
                        DeviceName = s.Device.Brand + " " + s.Device.Model,
                        Description = s.Description,
                        CreatedDate = s.CreatedDate,
                        TotalPrice = s.TotalPrice,
                        Status = s.Status.ToString()
                    })
                    .ToListAsync()
            };

            return dashboard;
        }
    }
}
