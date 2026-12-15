
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TeknoServis.Web.Models;
using TeknoServis.Infrastructure.Data;
using TeknoServis.Domain.Entities;
using TeknoServis.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Mail;

namespace TeknoServis.Web.Controllers
{
    public class HomeController : Controller
    {


        private readonly TeknoServisDbContext _context;

        public HomeController(TeknoServisDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> TrackService(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                TempData["TrackErrorMessage"] = "Lütfen takip numaranızı girin.";
                return RedirectToAction("Index");
            }

            trackingNumber = trackingNumber.Trim().ToUpperInvariant();

            var serviceRequest = await _context.ServiceRequests
                .Include(sr => sr.Device)
                .Where(sr => sr.TrackingNumber == trackingNumber)
                .Select(sr => new
                {
                    sr.Id,
                    sr.TrackingNumber,
                    sr.CreatedDate,
                    sr.Status,
                    DeviceName = sr.Device.Brand + " " + sr.Device.Model
                })
                .FirstOrDefaultAsync();

            if (serviceRequest == null)
            {
                TempData["TrackErrorMessage"] = "Bu takip numarasıyla eşleşen servis talebi bulunamadı.";
                return RedirectToAction("Index");
            }

            var transactions = await _context.ServiceTransactions
                .Where(st => st.ServiceRequestId == serviceRequest.Id)
                .OrderByDescending(st => st.TransactionDate)
                .Select(st => new
                {
                    st.Description,
                    st.TransactionDate,
                    st.PreviousStatus,
                    st.NewStatus
                })
                .ToListAsync();

            ViewBag.ServiceRequest = serviceRequest;
            ViewBag.Transactions = transactions;

            return View("TrackService");
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateServiceRequest(
            string firstName,
            string lastName,
            string phoneNumber,
            string email,
            string brand,
            string model,
            string description)
        {

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(brand) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(description))
            {
                TempData["ErrorMessage"] = "Lütfen tüm alanları doldurun.";
                return RedirectToAction("Index");
            }


            firstName = firstName.Trim();
            lastName = lastName.Trim();
            phoneNumber = phoneNumber
         .Replace(" ", "")
     .Replace("-", "")
            .Replace("(", "")
     .Replace(")", "");


            if (phoneNumber.Length < 10 || phoneNumber.Length > 15 ||
                !phoneNumber.All(char.IsDigit))
            {
                TempData["ErrorMessage"] = "Lütfen geçerli bir telefon numarası girin.";
                return RedirectToAction("Index");
            }


            try
            {
                var mailAddress = new MailAddress(email);

                if (mailAddress.Address != email)
                {
                    TempData["ErrorMessage"] = "Lütfen geçerli bir e-posta adresi girin.";
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                TempData["ErrorMessage"] = "Lütfen geçerli bir e-posta adresi girin.";
                return RedirectToAction("Index");
            }


            email = email.Trim();
             brand = brand.Trim();
                      model = model.Trim();
         description = description.Trim();

            email = email.ToLowerInvariant();



            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);

            if (customer == null)
            {
                customer = new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = phoneNumber,
                    Email = email,
                    Address = ""
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }



            var device = await _context.Devices
                .FirstOrDefaultAsync(d =>
                    d.CustomerId == customer.Id &&
                    d.Brand == brand &&
                    d.Model == model);

            if (device == null)
            {
                device = new Device
                {
                    Brand = brand,
                    Model = model,
                    SerialNumber = "",
                    ProblemDescription = description,
                    CustomerId = customer.Id
                };

                _context.Devices.Add(device);
                await _context.SaveChangesAsync();
            }


            var trackingNumber = "TS-" +
                DateTime.Now.Year + "-" +
                Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();


            var serviceRequest = new ServiceRequest
            {
                TrackingNumber = trackingNumber,
                CustomerId = customer.Id,
                DeviceId = device.Id,
                   Description = description,
                CreatedDate = DateTime.Now,
                  TotalPrice = 0,
                Status = ServiceStatus.Pending
                    
            };

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Servis talebiniz başarıyla oluşturuldu.";

            TempData["TrackingNumber"] = trackingNumber;

            return RedirectToAction("Index");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
