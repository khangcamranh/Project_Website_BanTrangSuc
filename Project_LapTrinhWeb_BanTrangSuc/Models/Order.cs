using Project_LapTrinhWeb_BanTrangSuc.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using static Project_LapTrinhWeb_BanTrangSuc.Identity.AppUser;

namespace Project_LapTrinhWeb_BanTrangSuc.Models
{
    [Table("Order")]
    public class Order
    {
        [Key]
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // Trạng thái
        [ForeignKey("User")]
        public string UserId { get; set; } // Khóa ngoại trỏ đến bảng Users (Identity)
        public virtual AppUser User { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new HashSet<OrderDetail>();
    }
}