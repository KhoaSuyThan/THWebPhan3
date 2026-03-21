using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebsiteBanHang.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } // Liên kết với ApplicationUser
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        public string ShippingAddress { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}