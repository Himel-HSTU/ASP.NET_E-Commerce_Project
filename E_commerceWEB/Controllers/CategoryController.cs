using E_Commerce.DataAccess.Data;
using E_Commerce.DataAccess.Repository.IRepository;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;

        public CategoryController(ICategoryRepository db)
        {
            _categoryRepo = db;
        }
        public IActionResult Index()
        {
            List<Category> categoryList = _categoryRepo.GetAll().ToList();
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
                _categoryRepo.Add(obj);
                _categoryRepo.Save();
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
            Category categoryFromDb = _categoryRepo.Get(u => u.Id == id); 
            // Find() -> find only works on primary key
            //Category? categoryFromDb1 = _categoryRepo.GetAll().FirstOrDefault(u=>u.Id==id);
           // Category? categoryFromDb2 = _categoryRepo.GetAll().Where(u => u.Id == id).FirstOrDefault();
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
                _categoryRepo.Update(obj);
                _categoryRepo.Save();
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
            Category categoryFromDb = _categoryRepo.Get(u => u.Id == id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        } 
        [HttpPost,ActionName("DeleteCategory")]
        public IActionResult DeleteCategoryPOST(int? id)
        {
            Category? obj = _categoryRepo.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _categoryRepo.Remove(obj);
            _categoryRepo.Save();
            TempData["success"] = "Category Deleted Successfully";
            return RedirectToAction("Index", "Category");
        }
    }
} 
