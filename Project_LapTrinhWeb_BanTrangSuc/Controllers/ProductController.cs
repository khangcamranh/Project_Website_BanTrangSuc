using Project_LapTrinhWeb_BanTrangSuc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Data.Entity;
using System.Threading.Tasks;   

namespace Project_LapTrinhWeb_BanTrangSuc.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product

        public ActionResult Index(int? id, string sort = "", string search="", int page = 1)
        {
            TrangSucDbContext db = new TrangSucDbContext();
            List<Product> products = db.Products.ToList();

            // LỌC theo Danh mục 
            if (id != null)
            {
                products = products.Where(p => p.CategoryID == id).ToList();
            }
            ViewBag.CategoryID = id;

            // LỌC theo Tên sản phẩm
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.ProductName.ToLower().Contains(search.ToLower())).ToList();
            }
            ViewBag.Search = search;

            // SẮP XẾP
            ViewBag.Sort = sort;
            switch (sort)
            {
                case "price-desc":  // Giá giảm dần
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                case "price-asc":   // Giá tăng dần
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "popularity":  // Phổ biến nhất (Ví dụ: sắp xếp theo ID giảm dần)
                    products = products.OrderByDescending(p => p.ProductID).ToList();
                    break;
                case "default":     // Mặc định (Sắp xếp theo ID tăng dần)
                default:
                    products = products.OrderBy(p => p.ProductID).ToList();
                    break;

            }

            // PHÂN TRANG
            int soluong = 6;
            int slsp = products.Count();
            int slpage = (int)Math.Ceiling((double)slsp / soluong);
            if (page < 1) page = 1;
            if (page > slpage) page = slpage;
            products = products.Skip((page - 1) * soluong).Take(soluong).ToList();
            ViewBag.slpage = slpage;
            ViewBag.page = page;


            return View(products);
        }

        public ActionResult Detail(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            TrangSucDbContext db = new TrangSucDbContext();
            Product product = db.Products.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }
            List<Product> relatedProducts = new List<Product>();
            if (product.CategoryID.HasValue)
            {
                relatedProducts = db.Products
                    .Where(row => row.CategoryID == product.CategoryID && row.ProductID != product.ProductID).ToList();
            }
            ViewBag.RelatedProducts = relatedProducts;
            return View(product);
        }
    }
}