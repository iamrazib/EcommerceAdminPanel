using Microsoft.AspNetCore.Mvc;

namespace EcommerceAdmin.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Dashboard", new { area = "Admin" });
}
