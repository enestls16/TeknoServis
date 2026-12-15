using System;
using System.Collections.Generic;
using System.Text;
using TeknoServis.Application.DTOs;





namespace TeknoServis.Application.Interfaces
{
    public interface IServiceRequestService
    {
        Task<List<ServiceRequestDto>> GetAllAsync();

        Task<ServiceRequestDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(ServiceRequestDto request);

        Task UpdateAsync(ServiceRequestDto request);

        Task DeleteAsync(int id);

        Task<ServiceRequestDetailsDto?> GetDetailsAsync(int id);

        Task AddTransactionAsync(CreateServiceTransactionDto transaction);
    }
}
