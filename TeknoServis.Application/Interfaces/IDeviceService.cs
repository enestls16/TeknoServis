using System;
using System.Collections.Generic;
using System.Text;


using TeknoServis.Application.DTOs;

namespace TeknoServis.Application.Interfaces
{
    public interface IDeviceService
    {
        Task<List<DeviceDto>> GetAllAsync();

        Task<DeviceDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(DeviceDto device);

        Task UpdateAsync(DeviceDto device);

        Task DeleteAsync(int id);
    }
}

