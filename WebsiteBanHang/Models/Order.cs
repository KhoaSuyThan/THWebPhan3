using System.ComponentModel.DataAnnotations;

namespace WebsiteBanHang.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } // Liên kết với ApplicationUser
        public ApplicationUser User { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; } // Chờ duyệt, Đã giao, Hủy...
        public string ShippingAddress { get; set; }
    }
}