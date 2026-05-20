using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiDotnet9.Data;
using WebApiDotnet9.Entity;
using Microsoft.EntityFrameworkCore;

namespace WebApiDotnet9.Controllers
{
    public class AdminController : Controller
    {
        private readonly WebDbContext _context;

        public AdminController(WebDbContext context)
        {
            _context = context;
        }

        public IActionResult IndexAdmin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IndexAdmin(Prices obj)
        {
            if (ModelState.IsValid)
            {
                _context.Prices.Add(obj);
                _context.SaveChanges();
                return RedirectToAction("ResultAdmin");
            }
            return View(obj);
        }

        public IActionResult ResultAdmin()
        {
           IEnumerable<Prices>allPrice = _context.Prices;

            return View(allPrice);
        }

        public IActionResult Edit(int? Id)
        {
            if(Id == null)
            {
                return NotFound();
            }
            var obj = _context.Prices.Find(Id);
            if(obj == null)
            {
                return NotFound();
            }
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Prices obj)
        {
            if (ModelState.IsValid)
            {
                _context.Prices.Update(obj);
                _context.SaveChanges();
                return RedirectToAction("ResultAdmin");
            }
            return View(obj);
        }
        public IActionResult Delete(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var obj = _context.Prices.Find(Id);
            if (obj == null)
            {
                return NotFound();
            }
            _context.Prices.Remove(obj);
            _context.SaveChanges();
            return RedirectToAction("ResultAdmin");
        }
    }
}
