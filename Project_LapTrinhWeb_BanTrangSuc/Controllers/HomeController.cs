using Project_LapTrinhWeb_BanTrangSuc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; 
using System.Threading.Tasks; 

namespace Project_LapTrinhWeb_BanTrangSuc.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            TrangSucDbContext db = new TrangSucDbContext();
            //var bestSellingProducts = db.OrderDetails
            //    .GroupBy(od => od.ProductID)
            //    .Select(g => new
            //    {
            //        ProductID = g.Key,
            //        TotalQuantity = g.Sum(od => od.Quantity)
            //    })
            //    .OrderByDescending(x => x.TotalQuantity)
            //    .Take(8)
            //    .ToList();

            var bestSellingProducts = db.Products
                .OrderByDescending(p => p.ProductID)
                .Take(8) // Lấy 8 sản phẩm
                .ToList();

            return View(bestSellingProducts);
        }

        public ActionResult DanhMuc()
        {
            TrangSucDbContext db = new TrangSucDbContext();
            List<Category> categories = db.Categories.ToList();
            return PartialView(categories);
        }
    }
}