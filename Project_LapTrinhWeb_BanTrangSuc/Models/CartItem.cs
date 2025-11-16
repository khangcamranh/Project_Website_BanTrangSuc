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
    [Table("CartItem")]
    public class CartItem
    {
        [Key]
        public int CartItemID { get; set; } // Khóa chính của giỏ hàng

        public int Quantity { get; set; } // Số lượng

        // Khóa ngoại trỏ đến Bảng User (AspNetUsers)
        [ForeignKey("User")]
        public string UserId { get; set; }

        // Khóa ngoại trỏ đến Bảng Product
        [ForeignKey("Product")]
        public int ProductID { get; set; }

        // Thuộc tính điều hướng
        public virtual AppUser User { get; set; }
        public virtual Product Product { get; set; }
    }
}