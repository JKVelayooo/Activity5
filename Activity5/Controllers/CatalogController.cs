using Microsoft.AspNetCore.Mvc;
using EatswayMini.Web.Models;
using Activity5.Data; 
using System.Linq;

namespace EatswayMini.Web.Controllers
{
    public class CatalogController : Controller
    {
    
        private readonly ApplicationDbContext _context;

        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

    
        public IActionResult Index()
        {
            var items = _context.CatalogItems.ToList();
            return View(items);
        }

    
        [HttpGet]
        public IActionResult Create() => View();


        [HttpPost]
        public IActionResult Create(CatalogItem item)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(item.Name) && item.Price > 0)
            {
                _context.CatalogItems.Add(item);
                _context.SaveChanges(); 
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Invalid item details. Ensure name is populated and price > 0.");
            return View(item);
        }

     
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.CatalogItems.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

       
        [HttpPost]
        public IActionResult Edit(CatalogItem item)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(item.Name) && item.Price > 0)
            {
                _context.CatalogItems.Update(item);
                _context.SaveChanges(); 
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Unable to update item. Please check inputs.");
            return View(item);
        }


        public IActionResult Delete(int id)
        {
            var item = _context.CatalogItems.Find(id);
            if (item != null)
            {
                _context.CatalogItems.Remove(item);
                _context.SaveChanges(); 
            }
            return RedirectToAction(nameof(Index));
        }
    }
}