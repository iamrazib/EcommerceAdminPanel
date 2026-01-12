using EcommerceAdmin.Application.Interfaces;
using EcommerceAdmin.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAdmin.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    //public IActionResult Index() => View();

    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public DashboardController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalProducts = await _productService.CountAsync(),
            TotalCategories = await _categoryService.CountAsync()
        };

        return View(vm);
    }
}
