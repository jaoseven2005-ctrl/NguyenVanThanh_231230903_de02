using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NguyenVanThanh_231230903_de02.Models;

namespace NguyenVanThanh_231230903_de02.Controllers
{
    public class nvtHomeController : Controller
    {
        

        public IActionResult nvtIndex()
        {
            return View();
        }

        public IActionResult nvtAbout()
        {
            return View();
        }

        public IActionResult nvtContact()
        {
            return View();
        }
    }
}
