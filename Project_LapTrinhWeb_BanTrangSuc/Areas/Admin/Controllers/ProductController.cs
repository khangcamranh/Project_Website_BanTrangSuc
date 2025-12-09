using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project_LapTrinhWeb_BanTrangSuc.Models;

namespace Project_LapTrinhWeb_BanTrangSuc.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        // GET: Admin/Product
        public ActionResult Index()
        {
            TrangSucDbContext ts = new TrangSucDbContext();
            List<Product> pro = ts.Products.ToList();
            return View(pro);
        }
        public ActionResult Add()
        {
            return View();
        }

    }
}