using E_Commerce_RazorPagesProject.Data;
using E_Commerce_RazorPagesProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_Commerce_RazorPagesProject.Pages.Categories
{
    [BindProperties]
    public class CreateCategoryModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        
        public Category Category { get; set; }
        public CreateCategoryModel(ApplicationDbContext db)
        {
            _db = db;
        }
        public void OnGet() 
        {
        }   
        public IActionResult OnPost()
        {
            _db.Categories.Add(Category);
            _db.SaveChanges(); 
            return RedirectToPage("Index");
        }
    }
}
