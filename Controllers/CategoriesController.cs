using Microsoft.AspNetCore.Mvc;
using StoreApp.Data;
using StoreApp.Models;

namespace StoreApp.Controllers
{
    public class CategoriesController : Controller
    {
        private ApplicationDbContext _context;

        // We do not write "new". We ask for the context in the constructor.
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // READ: /Categories
        public IActionResult Index()
        {
            List<Category> categories = _context.Categories.ToList();
            return View(categories);
        }

        // CREATE, step 1: show the empty form
        public IActionResult Create()
        {
            return View();
        }

        // CREATE, step 2: the form comes back
        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // UPDATE, step 1: show the form with the old values
        public IActionResult Edit(int id)
        {
            Category? category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // UPDATE, step 2: the form comes back
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Category? category = _context.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
