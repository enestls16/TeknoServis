
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Domain.Entities;
using TeknoServis.Infrastructure.Data;

namespace TeknoServis.Infrastructure.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly TeknoServisDbContext _context;

        public DeviceService(TeknoServisDbContext context)
        {
            _context = context;
        }

        public async Task<List<DeviceDto>> GetAllAsync()
        {
            return await _context.Devices
                .Include(d => d.Customer)
                .Select(d => new DeviceDto
                {
                    Id = d.Id,
                    Brand = d.Brand,
                    Model = d.Model,
                    SerialNumber = d.SerialNumber,
                    ProblemDescription = d.ProblemDescription,
                    CustomerId = d.CustomerId,
                    CustomerName = d.Customer.FirstName + " " + d.Customer.LastName
                })
                .ToListAsync();
        }

        public async Task<DeviceDto?> GetByIdAsync(int id)
        {
            var device = await _context.Devices
                .Include(d => d.Customer)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
                return null;

            return new DeviceDto
            {
                Id = device.Id,
                Brand = device.Brand,
                Model = device.Model,
                SerialNumber = device.SerialNumber,
                ProblemDescription = device.ProblemDescription,
                CustomerId = device.CustomerId,
                CustomerName = device.Customer.FirstName + " " + device.Customer.LastName
            };
        }

        public async Task<int> CreateAsync(DeviceDto device)
        {
            var entity = new Device
            {
                Brand = device.Brand,
                Model = device.Model,
                SerialNumber = device.SerialNumber,
                ProblemDescription = device.ProblemDescription,
                CustomerId = device.CustomerId
            };

            _context.Devices.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task UpdateAsync(DeviceDto device)
        {
            var entity = await _context.Devices.FindAsync(device.Id);

            if (entity == null)
                throw new InvalidOperationException("Cihaz bulunamadı.");

            entity.Brand = device.Brand;
            entity.Model = device.Model;
            entity.SerialNumber = device.SerialNumber;
            entity.ProblemDescription = device.ProblemDescription;
            entity.CustomerId = device.CustomerId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                throw new InvalidOperationException("Cihaz bulunamadı.");

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
        }
    }
}
