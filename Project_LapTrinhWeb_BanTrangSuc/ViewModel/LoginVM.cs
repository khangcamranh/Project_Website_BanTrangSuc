using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Project_LapTrinhWeb_BanTrangSuc.ViewModel
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username connot be blank!")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password connot be blank!")]
        public string Password { get; set; }
        [Display(Name = "Ghi nhớ tôi")]
        public bool RememberMe { get; set; }
    }
}