
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Domain.Entities;
using TeknoServis.Infrastructure.Data;

namespace TeknoServis.Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly TeknoServisDbContext _context;

        public CustomerService(TeknoServisDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            return await _context.Customers
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    Address = c.Address
                })
                .ToListAsync();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return null;

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address
            };
        }


        public async Task<CustomerDetailsDto?> GetDetailsAsync(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Devices)
                .Include(c => c.ServiceRequests)
                    .ThenInclude(s => s.Device)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return null;

            return new CustomerDetailsDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address,

                Devices = customer.Devices.Select(d => new DeviceDto
                {
                    Id = d.Id,
                    Brand = d.Brand,
                    Model = d.Model,
                    SerialNumber = d.SerialNumber,
                    ProblemDescription = d.ProblemDescription,
                    CustomerId = d.CustomerId
                }).ToList(),

                ServiceRequests = customer.ServiceRequests.Select(s => new ServiceRequestDto
                {
                    Id = s.Id,
                    CustomerId = s.CustomerId,
                    DeviceId = s.DeviceId,
                    DeviceName = s.Device.Brand + " " + s.Device.Model,
                    Description = s.Description,
                    CreatedDate = s.CreatedDate,
                    TotalPrice = s.TotalPrice,
                    Status = s.Status.ToString()
                }).ToList()
            };
        }


        public async Task<int> CreateAsync(CustomerDto customer)
        {
            var entity = new Customer
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Address = customer.Address
            };

            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        public async Task UpdateAsync(CustomerDto customer)
        {
            var entity = await _context.Customers.FindAsync(customer.Id);

            if (entity == null)
                throw new InvalidOperationException("Müşteri bulunamadı.");

            entity.FirstName = customer.FirstName;
            entity.LastName = customer.LastName;
            entity.PhoneNumber = customer.PhoneNumber;
            entity.Email = customer.Email;
            entity.Address = customer.Address;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                throw new InvalidOperationException("Müşteri bulunamadı.");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
