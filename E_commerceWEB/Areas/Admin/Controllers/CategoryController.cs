using E_Commerce.DataAccess.Data;
using E_Commerce.DataAccess.Repository.IRepository;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_commerceWEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork db)
        {
            _unitOfWork = db;
        }
        public IActionResult Index()
        {
            List<Category> categoryList = _unitOfWork.Category.GetAll().ToList();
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
                _unitOfWork.Category.Add(obj);
                _unitOfWork.Save();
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
            Category categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id); 
            // Find() -> find only works on primary key
            //Category? categoryFromDb1 = _unitOfWork.Category.GetAll().FirstOrDefault(u=>u.Id==id);
           // Category? categoryFromDb2 = _unitOfWork.Category.GetAll().Where(u => u.Id == id).FirstOrDefault();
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
                _unitOfWork.Category.Update(obj);
                _unitOfWork.Save();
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
            Category categoryFromDb = _unitOfWork.Category.Get(u => u.Id == id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        } 
        [HttpPost,ActionName("DeleteCategory")]
        public IActionResult DeleteCategoryPOST(int? id)
        {
            Category? obj = _unitOfWork.Category.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.Category.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Category Deleted Successfully";
            return RedirectToAction("Index", "Category");
        }
    }
} 
