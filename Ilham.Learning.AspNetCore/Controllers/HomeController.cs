using System.Diagnostics;
using Ilham.Learning.AspNetCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ilham.Learning.AspNetCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Belajar()
        {
            Mahasiswa m = new Mahasiswa
            {
                Nama = "Ilham",
                Umur = 16,
                Jurusan = "Rekayasa Perangkat Lunak"
            };
            return View(m);
        }

        public IActionResult InputMahasiswa()
        {
            return View();
        }

        [HttpPost]
        public IActionResult InputMahasiswa(Mahasiswa m)
        {
            if (!ModelState.IsValid)
            {
                return View(m);
            }
            return View("Belajar", m);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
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
