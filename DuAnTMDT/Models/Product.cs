namespace DuAnTMDT.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        // CỰC KỲ QUAN TRỌNG: Thêm dấu ? vào sau chữ Category
        // Nếu không có ?, ModelState sẽ bắt lỗi vì form không gửi về đối tượng Category nguyên vẹn
        public virtual Category? Category { get; set; }
    }
}