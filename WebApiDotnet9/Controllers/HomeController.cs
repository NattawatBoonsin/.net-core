using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApiDotnet9.Data;
using WebApiDotnet9.Entity;
using WebApiDotnet9.Models;

namespace WebApiDotnet9.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly WebDbContext _context;

        public HomeController(ILogger<HomeController> logger, WebDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Customers obj)
        {
            if (ModelState.IsValid)
            {
                _logger.LogWarning("ModelState ??? valid");
                _context.Customers.Add(obj);
                _context.SaveChanges();
                return RedirectToAction("Privacy");
            }
            return View(obj);
        }

        public IActionResult Privacy(string searchString = null, DateTime? startDate = null,int? sizeselect = null)
        {
            var customers = from c in _context.Customers
                            select c;

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(c => c.Name.Contains(searchString));
            }
            if (startDate != null)
            {
                customers = customers.Where(c => c.OrderDate.Date == startDate.Value.Date);
            }
            if(sizeselect.HasValue)
            {
                customers = customers.Where(c => (int)c.Size == sizeselect.Value);
            }
            var customerList = customers
                 .Where(c => c.OrderDate.Date >= DateTime.Today)
                .ToList(); 
            var sortedCustomers = customerList.OrderBy(c => Math.Abs((c.OrderDate - DateTime.Today).TotalDays)).ToList(); 
            return View(sortedCustomers);
        }


        public IActionResult Detail(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var obj = _context.Customers.Find(Id);
            if (obj == null)
            {
                return NotFound();
            }

            var price = _context.Prices
                .Where(p => p.SizePrice == (WebApiDotnet9.Entity.Prices.SizePriceType)obj.Size)
                .OrderByDescending(p => p.PriceId)
                .FirstOrDefault();
            ViewBag.MinWeight = price?.MinWeight;
            ViewBag.MaxWeight = price?.MaxWeight;
            ViewBag.Pig = price?.PricePig;

            return View(obj);
        }

        public IActionResult Edit(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var obj = _context.Customers.Find(Id);
            if (obj == null)
            {
                return NotFound();
            }
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Customers obj)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Update(obj);
                _context.SaveChanges();
                return RedirectToAction("Detail", new { Id = obj.CustomerId });
            }
            return View(obj);
        }

        public IActionResult Delete(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }
            var obj = _context.Customers.Find(Id);
            if (obj == null)
            {
                return NotFound();
            }
            _context.Customers.Remove(obj);
            _context.SaveChanges();
            return RedirectToAction("Privacy");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
