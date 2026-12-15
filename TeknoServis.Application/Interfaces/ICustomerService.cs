using System;
using System.Collections.Generic;
using System.Text;
using TeknoServis.Application.DTOs;


namespace TeknoServis.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllAsync();

        Task<CustomerDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CustomerDto customer);

        Task UpdateAsync(CustomerDto customer);

        Task DeleteAsync(int id);

        Task<CustomerDetailsDto?> GetDetailsAsync(int id);
    }
}


