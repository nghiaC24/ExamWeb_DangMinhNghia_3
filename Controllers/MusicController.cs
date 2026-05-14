using Microsoft.AspNetCore.Mvc;
using ExamWeb_DangMinhNghia.Data;
using ExamWeb_DangMinhNghia.Models;

namespace ExamWeb_DangMinhNghia.Controllers
{
    public class MusicController : Controller
    {
        private readonly AppDbContext _context;

        public MusicController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.DiaNhacs.ToList();
            return View(list);
        }

        public IActionResult Add() => View();

        [HttpPost]
        public IActionResult Add(DiaNhac dn)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhacs.Add(dn);
                _context.SaveChanges();
                TempData["Message"] = "Thêm mới thành công!";
                return RedirectToAction("Index");
            }
            return View(dn);
        }

        public IActionResult Update(int id)
        {
            var dn = _context.DiaNhacs.Find(id);
            if (dn == null) return NotFound();
            return View(dn);
        }

        [HttpPost]
        public IActionResult Update(DiaNhac dn)
        {
            if (ModelState.IsValid)
            {
                _context.Update(dn);
                _context.SaveChanges();
                TempData["Message"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }
            return View(dn);
        }

        public IActionResult Delete(int id)
        {
            var dn = _context.DiaNhacs.Find(id);
            if (dn != null)
            {
                _context.DiaNhacs.Remove(dn);
                _context.SaveChanges();
                TempData["Message"] = "Xóa thành công!";
            }
            return RedirectToAction("Index");
        }
    }
}