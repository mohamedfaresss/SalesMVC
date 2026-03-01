using Microsoft.AspNetCore.Mvc;
using SalesMVC.Repositories;

namespace SalesMVC.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly ProductRepository _productRepo;

        public InvoicesController(ProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products =
                await _productRepo.GetAll();

            return View();
        }
    }
}