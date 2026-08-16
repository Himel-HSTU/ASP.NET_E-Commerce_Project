using E_Commerce.DataAccess.Data;
using E_Commerce.DataAccess.Repository.IRepository;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_commerceWEB.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductController(IUnitOfWork db)
        {
            _unitOfWork = db;
        }
        public IActionResult Index()
        {
            List<Product> productList = _unitOfWork.Product.GetAll().ToList();
            
            return View(productList);
        }
        public IActionResult CreateProduct() {
            IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            ViewBag.CategoryList = CategoryList; // We can use ViewBag,ViewData,TempData to pass data from controller to view
            return View();

        }
        [HttpPost]
        public IActionResult CreateProduct(Product obj)
        {
            if (obj.Title.ToLower()=="test")
            {
                ModelState.AddModelError("", "You Can't Use Test as a Product Name ");
            }
            if (ModelState.IsValid)
            {
                _unitOfWork.Product.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "Product Created Successfully";
                return RedirectToAction("Index", "Product"); // view name,contoller name
            }
            return View();
            
        }

        public IActionResult EditProduct(int? id)
        {
            if (id==null || id==0)
            {
                return NotFound();
            }
            Product productFromDb = _unitOfWork.Product.Get(u => u.Id == id);
            // Find() -> find only works on primary key
            //Product? productFromDb1 = _unitOfWork.Product.GetAll().FirstOrDefault(u=>u.Id==id);
           // Product? productFromDb2 = _unitOfWork.Product.GetAll().Where(u => u.Id == id).FirstOrDefault();
           //last two works on any data field
            if (productFromDb== null)
            {
                return NotFound();  
            }
            return View(productFromDb);
        }
        [HttpPost]
        public IActionResult EditProduct(Product obj)
        {
            
            if (ModelState.IsValid)
            {
                _unitOfWork.Product.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "Product Updated Successfully";
                return RedirectToAction("Index", "Product"); // view name,contoller name
            }
            return View();
        }

        public IActionResult DeleteProduct(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Product productFromDb = _unitOfWork.Product.Get(u => u.Id == id);
            if (productFromDb == null)
            {
                return NotFound();
            }
            return View(productFromDb);
        } 
        [HttpPost,ActionName("DeleteProduct")]
        public IActionResult DeleteProductPOST(int? id)
        {
            Product? obj = _unitOfWork.Product.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            _unitOfWork.Product.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "Product Deleted Successfully";
            return RedirectToAction("Index", "Product");
        }
    }
} 
