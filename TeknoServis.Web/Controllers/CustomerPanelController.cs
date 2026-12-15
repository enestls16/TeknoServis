
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeknoServis.Application.Interfaces;
using TeknoServis.Domain.Entities;
using TeknoServis.Infrastructure.Data;

namespace TeknoServis.Web.Controllers
    
{
    [Authorize(Roles = "Customer")]
    public class CustomerPanelController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly TeknoServisDbContext _context;

        public CustomerPanelController(
    UserManager<ApplicationUser> userManager,
    TeknoServisDbContext context,
    IServiceRequestService serviceRequestService)
        {
            _userManager = userManager;
            _context = context;
            _serviceRequestService = serviceRequestService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Devices()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydınız bulunamadı.");

            var devices = await _context.Devices
                .Where(d => d.CustomerId == customer.Id)
                .ToListAsync();

            return View(devices);
        }

        private readonly IServiceRequestService _serviceRequestService;
        public async Task<IActionResult> ServiceRequests()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydınız bulunamadı.");

            var requests = await _context.ServiceRequests
                .Include(sr => sr.Device)
                .Where(sr => sr.CustomerId == customer.Id)
                .ToListAsync();

            return View(requests);
        }


        [HttpGet]

        [HttpGet]
        public async Task<IActionResult> ServiceRequestDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydı bulunamadı.");

            var request = await _context.ServiceRequests
                .FirstOrDefaultAsync(sr =>
                    sr.Id == id && sr.CustomerId == customer.Id);

            if (request == null)
                return NotFound("Servis talebi bulunamadı.");

            var details = await _serviceRequestService.GetDetailsAsync(id);

            if (details == null)
                return NotFound("Servis detayları bulunamadı.");

            return View(details);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AccountDetails(string phoneNumber, string address)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound();

            customer.PhoneNumber = phoneNumber;
            customer.Address = address;

            await _context.SaveChangesAsync();

            return RedirectToAction("AccountDetails");
        }

        [HttpGet]
        public async Task<IActionResult> AccountDetails()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }



        [HttpGet]
        public async Task<IActionResult> CreateServiceRequest()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydınız bulunamadı.");

            var devices = await _context.Devices
                .Where(d => d.CustomerId == customer.Id)
                .ToListAsync();

            return View(devices);
        }


        [HttpGet]
        public IActionResult AddDevice()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDevice(
            string brand,
            string model,
            string serialNumber,
            string problemDescription)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydınız bulunamadı.");

            if (string.IsNullOrWhiteSpace(brand) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(serialNumber) ||
                string.IsNullOrWhiteSpace(problemDescription))
            {
                ModelState.AddModelError("", "Lütfen tüm alanları doldurun.");
                return View();
            }

            var device = new Device
            {
                Brand = brand.Trim(),
                Model = model.Trim(),
                SerialNumber = serialNumber.Trim(),
                ProblemDescription = problemDescription.Trim(),
                CustomerId = customer.Id
            };

            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return RedirectToAction("Devices");
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateServiceRequest(int deviceId, string description)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id);

            if (customer == null)
                return NotFound("Müşteri kaydınız bulunamadı.");

            var device = await _context.Devices
                .FirstOrDefaultAsync(d =>
                    d.Id == deviceId && d.CustomerId == customer.Id);

            if (device == null)
                return NotFound("Seçilen cihaz size ait değil.");

            if (string.IsNullOrWhiteSpace(description))
            {
                ModelState.AddModelError("", "Arıza açıklaması zorunludur.");

                var devices = await _context.Devices
                    .Where(d => d.CustomerId == customer.Id)
                    .ToListAsync();

                return View(devices);
            }

            var request = new ServiceRequest
            {
                CustomerId = customer.Id,
                DeviceId = device.Id,
                Description = description,
                TrackingNumber = Guid.NewGuid().ToString("N")[..12].ToUpper(),
                CreatedDate = DateTime.Now,
                TotalPrice = 0,
                Status = TeknoServis.Domain.Enums.ServiceStatus.Pending
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction("ServiceRequests");
        }




    }
}
