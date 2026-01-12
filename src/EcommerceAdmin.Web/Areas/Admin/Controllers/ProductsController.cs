using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceAdmin.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class ProductsController(IProductService productService, ICategoryService categoryService) : Controller
{
    public async Task<IActionResult> Index()
        => View(await productService.GetAllAsync(includeCategory: true));

    public async Task<IActionResult> Details(int id)
    {
        var item = await productService.GetByIdAsync(id, includeCategory: true);
        return item is null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(product);
        }

        await productService.CreateAsync(product);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await productService.GetByIdAsync(id, includeCategory: false);
        if (item is null) return NotFound();

        await LoadCategoriesAsync(item.CategoryId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.ProductId) return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(product.CategoryId);
            return View(product);
        }

        await productService.UpdateAsync(product);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await productService.GetByIdAsync(id, includeCategory: true);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await productService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        var categories = await categoryService.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "CategoryId", "Name", selectedId);
    }
}
