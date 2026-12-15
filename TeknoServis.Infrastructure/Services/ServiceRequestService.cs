using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Domain.Entities;
using TeknoServis.Domain.Enums;
using TeknoServis.Infrastructure.Data;
 


namespace TeknoServis.Infrastructure.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly TeknoServisDbContext _context;

        public ServiceRequestService(TeknoServisDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServiceRequestDto>> GetAllAsync()
        {
            return await _context.ServiceRequests
                .Include(s => s.Customer)
                .Include(s => s.Device)
                .Select(s => new ServiceRequestDto
                {
                    Id = s.Id,
                    TrackingNumber = s.TrackingNumber,
                    CustomerId = s.CustomerId,
                    CustomerName = s.Customer.FirstName + " " + s.Customer.LastName,
                    DeviceId = s.DeviceId,
                    DeviceName = s.Device.Brand + " " + s.Device.Model,
                    Description = s.Description,
                    CreatedDate = s.CreatedDate,
                    TotalPrice = s.TotalPrice,
                    Status = s.Status.ToString()
                })
                .ToListAsync();
        }

        public async Task<ServiceRequestDto?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests
                .Where(s => s.Id == id)
                .Select(s => new ServiceRequestDto
                {
                    Id = s.Id,
                    TrackingNumber = s.TrackingNumber,
                    CustomerId = s.CustomerId,
                    CustomerName = s.Customer.FirstName + " " + s.Customer.LastName,
                    DeviceId = s.DeviceId,
                    DeviceName = s.Device.Brand + " " + s.Device.Model,
                    Description = s.Description,
                    CreatedDate = s.CreatedDate,
                    TotalPrice = s.TotalPrice,
                    Status = s.Status.ToString()
                })
                .FirstOrDefaultAsync();
        }


        public async Task<int> CreateAsync(ServiceRequestDto request)
        {
            var trackingNumber = "TS-" +
                DateTime.Now.Year + "-" +
                Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            var serviceRequest = new ServiceRequest
            {
                TrackingNumber = trackingNumber,
                CustomerId = request.CustomerId,
                DeviceId = request.DeviceId,
                Description = request.Description,
                CreatedDate = DateTime.Now,
                TotalPrice = request.TotalPrice,
                Status = ServiceStatus.Pending
            };

            _context.ServiceRequests.Add(serviceRequest);

            await _context.SaveChangesAsync();

            return serviceRequest.Id;
        }



        public async Task UpdateAsync(ServiceRequestDto request)
        {
            var serviceRequest = await _context.ServiceRequests
                .FindAsync(request.Id);

            if (serviceRequest == null)
                return;

            serviceRequest.CustomerId = request.CustomerId;
            serviceRequest.DeviceId = request.DeviceId;
            serviceRequest.Description = request.Description;
            serviceRequest.TotalPrice = request.TotalPrice;

            if (Enum.TryParse<ServiceStatus>(request.Status, out var newStatus))
            {
                var previousStatus = serviceRequest.Status;

                if (previousStatus != newStatus)
                {
                    var transaction = new ServiceTransaction
                    {
                        ServiceRequestId = serviceRequest.Id,
                        Description = "Servis durumu güncellendi.",
                        Price = 0,
                        TransactionDate = DateTime.Now,
                        PreviousStatus = previousStatus.ToString(),
                        NewStatus = newStatus.ToString()
                    };

                    _context.ServiceTransactions.Add(transaction);

                    serviceRequest.Status = newStatus;
                }
            }

            await _context.SaveChangesAsync();
        }
  

        public async Task DeleteAsync(int id)
        {
            var serviceRequest = await _context.ServiceRequests
                .FindAsync(id);

            if (serviceRequest == null)
                return;

            _context.ServiceRequests.Remove(serviceRequest);
            await _context.SaveChangesAsync();
        }


        public async Task<ServiceRequestDetailsDto?> GetDetailsAsync(int id)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Device)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (request == null)
                return null;

            if (request.Customer == null)
                throw new Exception("Servis talebinin müşteri kaydı bulunamadı.");

            if (request.Device == null)
                throw new Exception("Servis talebinin cihaz kaydı bulunamadı.");

            var details = new ServiceRequestDetailsDto
            {
                Id = request.Id,
                TrackingNumber = request.TrackingNumber,
                CustomerName = request.Customer.FirstName + " " + request.Customer.LastName,
                CustomerPhone = request.Customer.PhoneNumber,
                DeviceName = request.Device.Brand + " " + request.Device.Model,
                SerialNumber = request.Device.SerialNumber,
                Description = request.Description,
                CreatedDate = request.CreatedDate,
                TotalPrice = request.TotalPrice,
                Status = request.Status.ToString()
            };

            details.Transactions = await _context.ServiceTransactions
                .Where(st => st.ServiceRequestId == id)
                .OrderByDescending(st => st.TransactionDate)
                .Select(st => new ServiceTransactionDto
                {
                    Id = st.Id,
                    Description = st.Description,
                    Price = st.Price,
                    TransactionDate = st.TransactionDate,
                    PreviousStatus = st.PreviousStatus,
                    NewStatus = st.NewStatus
                })
                .ToListAsync();

            return details;
        }

        public async Task AddTransactionAsync(CreateServiceTransactionDto transaction)
        {
            var serviceRequest = await _context.ServiceRequests
                .FirstOrDefaultAsync(sr => sr.Id == transaction.ServiceRequestId);

            if (serviceRequest == null)
                throw new Exception("Servis kaydı bulunamadı.");

            var newTransaction = new ServiceTransaction
            {
                ServiceRequestId = transaction.ServiceRequestId,
                Description = transaction.Description,
                Price = transaction.Price,
                TransactionDate = DateTime.Now
            };

            _context.ServiceTransactions.Add(newTransaction);

            serviceRequest.TotalPrice += transaction.Price;

            await _context.SaveChangesAsync();
        }

    }


}

