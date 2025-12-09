using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;
using static Project_LapTrinhWeb_BanTrangSuc.Identity.AppUser;
using Project_LapTrinhWeb_BanTrangSuc.Identity;

namespace Project_LapTrinhWeb_BanTrangSuc.Models
{
    public class TrangSucDbContext : IdentityDbContext<AppUser>
    {
        public TrangSucDbContext() : base("MyConnectionString") { }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<CartItem> CartItems { get; set; }

    }
}