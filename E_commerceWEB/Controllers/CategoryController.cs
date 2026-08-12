using E_commerceWEB.Data;
using E_commerceWEB.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceWEB.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Category> categoryList = _db.Categories.ToList();
            return View(categoryList);
        }
        public IActionResult CreateCategory() {
            return View();

        }
        [HttpPost]
        public IActionResult CreateCategory(Category obj)
        {
            if (obj.Name.ToLower()=="test")
            {
                ModelState.AddModelError("", "You Can't Use Test as a Category Name ");
            }
            if (ModelState.IsValid)
            {
                _db.Categories.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index", "Category"); // view name,contoller name
            }
            return View();
            
        }
    }
} 
