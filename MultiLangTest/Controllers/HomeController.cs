using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MultiLangTest.Models;
using System.Diagnostics;

namespace MultiLangTest.Controllers
{
    public class HomeController : Controller
    {

        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(IStringLocalizer<HomeController> localizer)
        {
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            ViewBag.Message = _localizer["Title"];
            return View();
        }


    }
}
