using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace E_commerceWEB.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(20)] // String Validation On Server Side
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        [Range(1,100,ErrorMessage ="Kindly Maintain The Display Order Range (1-100) !")] // Number Validaton on Server Side
        public int DisplayOrder { get; set; }
    }
}
