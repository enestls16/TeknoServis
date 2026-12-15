
using Microsoft.AspNetCore.Mvc;
using TeknoServis.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;


namespace TeknoServis.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = await _dashboardService.GetDashboardDataAsync();

            return View(dashboard);
        }
    }
}
