using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Student_System_Management.Models.Entities;
using Student_System_Management.Controllers;

namespace Student_System_Management.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        

        public IActionResult Admin()
        {
            return View();
        }
       
        public IActionResult User()
        {
            return View();
        }
    }
}
