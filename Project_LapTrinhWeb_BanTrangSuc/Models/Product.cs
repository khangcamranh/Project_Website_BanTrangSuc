using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Project_LapTrinhWeb_BanTrangSuc.Models
{
    [Table("Product")]
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public decimal? Price { get; set; } // giá

        public string Description { get; set; } // mô tả

        public string Image { get; set; } // hình ảnh

        // Khóa ngoại   
        [ForeignKey("Category")]
        public int? CategoryID { get; set; }

        // Thuộc tính điều hướng
        public virtual Category Category { get; set; }
    }
}