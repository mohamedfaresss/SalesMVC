using Microsoft.AspNetCore.Mvc;
using SalesMVC.Models;
using SalesMVC.Repositories;

namespace SalesMVC.Controllers;

public class ProductPricesController : Controller
{
    private readonly ProductPriceRepository _repo;

    public ProductPricesController(ProductPriceRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repo.GetAll());
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _repo.GetProducts();
        ViewBag.Types = await _repo.GetTypes();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductPrice model)
    {
        await _repo.Add(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.Products = await _repo.GetProducts();
        ViewBag.Types = await _repo.GetTypes();

        return View(await _repo.GetById(id));

    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductPrice model)
    {
        await _repo.Update(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        return View(await _repo.GetById(id));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int priceId)
    {
        await _repo.Delete(priceId);
        return RedirectToAction(nameof(Index));
    }
}