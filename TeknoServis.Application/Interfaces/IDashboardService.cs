using System;
using System.Collections.Generic;
using System.Text;

using TeknoServis.Application.DTOs;

namespace TeknoServis.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardDataAsync();
    }
}
