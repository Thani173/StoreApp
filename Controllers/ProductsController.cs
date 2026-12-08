using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreApp.Data;
using StoreApp.Models;

namespace StoreApp.Controllers
{
    public class ProductsController : Controller
    {
        private ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // READ the list. One to many: bring the category WITH each product.
        public IActionResult Index()
        {
            List<Product> products = _context.Products
                .Include(p => p.Category)
                .ToList();
            return View(products);
        }

        // READ one product with ALL its relations.
        public IActionResult Details(int id)
        {
            Product? product = _context.Products
                .Include(p => p.Category)   // one to many
                .Include(p => p.Detail)     // one to one
                .Include(p => p.Tags)       // many to many
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // CREATE, step 1: the form needs the categories and the tags.
        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(_context.Categories.ToList(), "Id", "Name");
            ViewBag.TagList = _context.Tags.ToList();
            return View();
        }

        // CREATE, step 2: the form comes back.
        [HttpPost]
        public IActionResult Create(Product product, string description, int[] tagIds)
        {
            // one to many: product.CategoryId is already filled by the form

            // one to one: make the detail and tie it to the product
            ProductDetail detail = new ProductDetail();
            detail.Description = description;
            product.Detail = detail;

            // many to many: find the chosen tags and tie them to the product
            List<Tag> chosenTags = _context.Tags
                .Where(t => tagIds.Contains(t.Id))
                .ToList();
            product.Tags = chosenTags;

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // UPDATE, step 1: show the form with the old values.
        public IActionResult Edit(int id)
        {
            Product? product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.CategoryList = new SelectList(
                _context.Categories.ToList(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // UPDATE, step 2: the form comes back with its hidden Id.
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            Product? existingProduct = _context.Products.Find(product.Id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            // Update only the fields in this form. Keep the existing Detail and Tags relations.
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DELETE
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Product? product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
