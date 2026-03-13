using System.ComponentModel.DataAnnotations;

namespace DuAnTMDT.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}