using Ilham.Learning.AspNetCore.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ilham.Learning.AspNetCore.Controllers
{
    public class MahasiswaController : Controller
    {
        private readonly AppDbContext _context;

        public MahasiswaController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        public IActionResult Index()
        {
            var data = _context.Mahasiswas.ToList();
            return View(data);
        }

        // CREATE (Form)
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (Simpan)
        [HttpPost]
        public IActionResult Create(Mahasiswa m)
        {
            if (ModelState.IsValid)
            {
                _context.Mahasiswas.Add(m);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(m);
        }

        // EDIT (Form)
        public IActionResult Edit(int id)
        {
            var data = _context.Mahasiswas.Find(id);
            if (data == null) return NotFound();
            return View(data);
        }

        // EDIT (Update)
        [HttpPost]
        public IActionResult Edit(Mahasiswa m)
        {
            _context.Mahasiswas.Update(m);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var data = _context.Mahasiswas.Find(id);
            if (data != null)
            {
                _context.Mahasiswas.Remove(data);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
