using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project_LapTrinhWeb_BanTrangSuc.ViewModel;
using Project_LapTrinhWeb_BanTrangSuc.Models;
using Project_LapTrinhWeb_BanTrangSuc.Identity;
using System.Web.Helpers;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;

namespace Project_LapTrinhWeb_BanTrangSuc.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(RegisterVM registerVM)
        {
            if (ModelState.IsValid)
            {
                var appDbContext = new AppDbContext();
                var userStore = new AppUserStore(appDbContext);
                var userManager = new AppUserManager(userStore);
                var passwordHasher = Crypto.HashPassword(registerVM.Password);
                var user = new AppUser()
                {
                    UserName = registerVM.Username,
                    FullName = registerVM.FullName,
                    Email = registerVM.Email,
                    Address = registerVM.Address,
                    PhoneNumber = registerVM.Phone,
                    DateOfBirth = registerVM.DateOfBirth,
                    PasswordHash = passwordHasher
                };
                if (userManager.FindByName(registerVM.Username) != null)
                {
                    ModelState.AddModelError("Username", "Username already exists!");
                    return View();
                }

                if (userManager.FindByEmail(registerVM.Email) != null)
                {
                    ModelState.AddModelError("Email", "Email already exists!");
                    return View();
                }
                

                IdentityResult result = userManager.Create(user);
                if (result.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Customer");
                    var authenticationManager = HttpContext.GetOwinContext().Authentication;
                    var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                    authenticationManager.SignIn(new AuthenticationProperties() { }, userIdentity);
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("New Error", "Register failed!");
                return View();
            }
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginVM loginVM)
        {
            var appDbContext = new AppDbContext();
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);
            var user = userManager.Find(loginVM.Username, loginVM.Password);
            if (user != null)
            {
                var authenticationManager = HttpContext.GetOwinContext().Authentication;
                var userIdentity = userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = loginVM.RememberMe
                };
                authenticationManager.SignIn(authProperties, userIdentity);
                if (userManager.IsInRole(user.Id, "Admin"))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("Password", "Invalid username or password!");
                return View(loginVM);
            }
        }

        public ActionResult Logout()
        {
            var authenticationManager = HttpContext.GetOwinContext().Authentication;
            authenticationManager.SignOut();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult MyProfile()
        {
            var appDbContext = new AppDbContext(); // Dùng DbContext
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);

            string currentUserId = User.Identity.GetUserId();
            AppUser currentUser = userManager.FindById(currentUserId);

            if (currentUser == null)
            {
                HttpContext.GetOwinContext().Authentication.SignOut();
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông báo thành công (nếu có) từ TempData
            ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View(currentUser);
        }


        [HttpPost]
        public ActionResult MyProfile(AppUser updatedUser)
        {
            var appDbContext = new AppDbContext(); // Dùng DbContext
            var userStore = new AppUserStore(appDbContext);
            var userManager = new AppUserManager(userStore);
            string currentUserId = User.Identity.GetUserId();
            AppUser currentUser = userManager.FindById(currentUserId);
            if (currentUser == null)
            {
                HttpContext.GetOwinContext().Authentication.SignOut();
                return RedirectToAction("Index", "Home");
            }
            // Cập nhật thông tin người dùng
            currentUser.FullName = updatedUser.FullName;
            currentUser.Email = updatedUser.Email;
            currentUser.Address = updatedUser.Address;
            currentUser.PhoneNumber = updatedUser.PhoneNumber;
            currentUser.DateOfBirth = updatedUser.DateOfBirth;
            IdentityResult result = userManager.Update(currentUser);
            if (result.Succeeded)
            {
                // Lưu thông báo thành công vào TempData
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("MyProfile");
            }
            else
            {
                ModelState.AddModelError("", "Update failed!");
                return View(currentUser);
            }
        }
    }
}