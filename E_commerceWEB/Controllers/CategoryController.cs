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
                TempData["success"] = "Category Created Successfully";
                return RedirectToAction("Index", "Category"); // view name,contoller name
            }
            return View();
            
        }

        public IActionResult EditCategory(int? id)
        {
            if (id==null || id==0)
            {
                return NotFound();
            }
            Category categoryFromDb = _db.Categories.Find(id); // find only works on primary key
            //Category? categoryFromDb1 = _db.Categories.FirstOrDefault(u=>u.Id==id);
           // Category? categoryFromDb2 = _db.Categories.Where(u => u.Id == id).FirstOrDefault();
           //last two works on any data field
            if (categoryFromDb== null)
            {
                return NotFound();  
            }
            return View(categoryFromDb);
        }
        [HttpPost]
        public IActionResult EditCategory(Category obj)
        {
            
            if (ModelState.IsValid)
            {
                _db.Categories.Update(obj);
                _db.SaveChanges();
                TempData["success"] = "Category Updated Successfully";
                return RedirectToAction("Index", "Category"); // view name,contoller name
            }
            return View();
        }

        public IActionResult DeleteCategory(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category categoryFromDb = _db.Categories.Find(id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        } 
        [HttpPost,ActionName("DeleteCategory")]
        public IActionResult DeleteCategoryPOST(int? id)
        {
            Category? obj = _db.Categories.Find(id);
            if (obj == null)
            {
                return NotFound();
            }
            _db.Categories.Remove(obj); 
            _db.SaveChanges();
            TempData["success"] = "Category Deleted Successfully";
            return RedirectToAction("Index", "Category");
        }
    }
} 
