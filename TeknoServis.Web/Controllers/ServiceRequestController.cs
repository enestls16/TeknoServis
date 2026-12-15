using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using TeknoServis.Infrastructure.Data;
using TeknoServis.Domain.Enums;

namespace TeknoServis.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly TeknoServisDbContext _context;

        public ServiceRequestController(
            IServiceRequestService serviceRequestService,
            TeknoServisDbContext context)
        {
            _serviceRequestService = serviceRequestService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _serviceRequestService.GetAllAsync();
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestDto request)
        {
            await _serviceRequestService.CreateAsync(request);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
                return NotFound();

            await LoadData();

            ViewBag.Statuses = new SelectList(
         Enum.GetValues<ServiceStatus>()
             .Select(s => new
             {
                 Value = s.ToString(),
                 Text = s switch
                 {
                     ServiceStatus.Pending => "Beklemede",
                     ServiceStatus.UnderReview => "İnceleniyor",
                     ServiceStatus.InProgress => "İşlem Devam Ediyor",
                     ServiceStatus.Completed => "Tamamlandı",
                     ServiceStatus.Delivered => "Teslim Edildi",
                     ServiceStatus.Cancelled => "İptal Edildi",
                     _ => s.ToString()
                 }
             }),
         "Value",
         "Text",
         request.Status
     );

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceRequestDto request)
        {
            await _serviceRequestService.UpdateAsync(request);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _serviceRequestService.DeleteAsync(id);

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> GetDevicesByCustomer(int customerId)
        {
            var devices = await _context.Devices
                .Where(d => d.CustomerId == customerId)
                .Select(d => new
                {
                    id = d.Id,
                    brand = d.Brand,
                    model = d.Model
                })
                .ToListAsync();

            return Json(devices);
        }


        private async Task LoadData()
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

        

          


            var devices = await _context.Devices.ToListAsync();

            ViewBag.Devices = new SelectList(
                devices.Select(d => new
                {
                    d.Id,
                    DeviceName = d.Brand + " " + d.Model
                }),
                "Id",
                "DeviceName"
            );


        }

        [HttpGet]
        public IActionResult AddTransaction(int id)
        {
            var transaction = new CreateServiceTransactionDto
            {
                ServiceRequestId = id
            };

            return View(transaction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTransaction(CreateServiceTransactionDto transaction)
        {
            await _serviceRequestService.AddTransactionAsync(transaction);

            return RedirectToAction("Details", new { id = transaction.ServiceRequestId });
        }

        public async Task<IActionResult> Details(int id)
        {
            var request = await _serviceRequestService.GetDetailsAsync(id);

            if (request == null)
                return NotFound();

            return View(request);
        }



    }
}
