using Microsoft.AspNetCore.Mvc;
using SalesMVC.Repositories;
using SalesMVC.Models;

namespace SalesMVC.Controllers
{
    public class CustomersController : Controller
    {
        private readonly CustomerRepository _repo;

        public CustomersController(CustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _repo.GetAll();
            return View(customers);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.PriceTypes =
                await _repo.GetPriceTypes();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            await _repo.Add(customer);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.PriceTypes =
                await _repo.GetPriceTypes();

            return View(await _repo.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer)
        {
            await _repo.Update(customer);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            return View(await _repo.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int customerId)
        {
            await _repo.Delete(customerId);
            return RedirectToAction(nameof(Index));
        }
    }
}