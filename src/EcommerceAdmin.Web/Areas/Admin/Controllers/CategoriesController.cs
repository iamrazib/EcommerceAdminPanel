using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAdmin.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class CategoriesController(ICategoryService categoryService) : Controller
{
    public async Task<IActionResult> Index()
        => View(await categoryService.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var item = await categoryService.GetByIdAsync(id);
        return item is null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid) return View(category);

        await categoryService.CreateAsync(category);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await categoryService.GetByIdAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.CategoryId) return BadRequest();
        if (!ModelState.IsValid) return View(category);

        await categoryService.UpdateAsync(category);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await categoryService.GetByIdAsync(id);
        if (category == null) return NotFound();

        ViewBag.HasProducts = await categoryService.HasProductsAsync(id);
        return View(category);

        //return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasProducts = await categoryService.HasProductsAsync(id);
        if (hasProducts)
        {
            TempData["Error"] = "Cannot delete this category because it has products. Move or delete the products first.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        await categoryService.DeleteAsync(id);
        TempData["Success"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
