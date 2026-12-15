
using Microsoft.AspNetCore.Mvc;
using TeknoServis.Application.DTOs;
using TeknoServis.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace TeknoServis.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllAsync();

            return View(customers);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CustomerDto customer)
        {
            await _customerService.CreateAsync(customer);

            return RedirectToAction("Index");
        }



        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetDetailsAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(CustomerDto customer)
        {
            await _customerService.UpdateAsync(customer);

            return RedirectToAction("Index");
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerService.DeleteAsync(id);

            return RedirectToAction("Index");
        }





    }
}
