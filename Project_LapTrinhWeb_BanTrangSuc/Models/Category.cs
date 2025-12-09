using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Project_LapTrinhWeb_BanTrangSuc.Models
{
    [Table("Category")]
    public class Category
    {
        [Key] 
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string CategoryIcon { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public Category()
        {
            this.Products = new HashSet<Product>();
        }
    }
}