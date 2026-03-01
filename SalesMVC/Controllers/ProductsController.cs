using Microsoft.AspNetCore.Mvc;
using SalesMVC.Models;
using SalesMVC.Repositories;

namespace SalesMVC.Controllers;

public class ProductsController : Controller
{
    private readonly ProductRepository _repo;

    public ProductsController(ProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repo.GetAll());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        await _repo.Add(product);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        return View(await _repo.GetById(id));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Product product)
    {
        await _repo.Update(product);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        return View(await _repo.GetById(id));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int productId)
    {
        await _repo.Delete(productId);
        return RedirectToAction(nameof(Index));
    }
}