using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Infrastructure.Data;

namespace TeknoServis.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DeviceController : Controller
    {
        private readonly IDeviceService _deviceService;
        private readonly TeknoServisDbContext _context;

        public DeviceController(
            IDeviceService deviceService,
            TeknoServisDbContext context)
        {
            _deviceService = deviceService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var devices = await _deviceService.GetAllAsync();

            return View(devices);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCustomers();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceDto device)
        {
            await _deviceService.CreateAsync(device);

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var device = await _deviceService.GetByIdAsync(id);

            if (device == null)
            {
                return NotFound();
            }

            await LoadCustomers();

            return View(device);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DeviceDto device)
        {
            await _deviceService.UpdateAsync(device);

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _deviceService.DeleteAsync(id);

            return RedirectToAction("Index");
        }
         

        private async Task LoadCustomers()
        {
            var customers = await _context.Customers.ToListAsync();

            ViewBag.Customers = new SelectList(
                customers.Select(c => new
                {
                    c.Id,
                    FullName = c.FirstName + " " + c.LastName
                }),
                "Id",
                "FullName"
            );
        }
    }
}
