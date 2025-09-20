using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Web.Mvc;
using VvaLab03.Models;
using Unipluss.Sign.ExternalContract.Entities;

namespace VvaLab03.Controllers
{
    public class VvaHomeController : Controller
    {
        private readonly ILogger<VvaHomeController> _logger;

        public VvaHomeController(ILogger<VvaHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult VvaIndex()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult VvaAbout()
        {
            return View();
        }

        public IActionResult VvaViewIf()
        {
            return View();
        }
        public IActionResult VvaViewLoop()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}