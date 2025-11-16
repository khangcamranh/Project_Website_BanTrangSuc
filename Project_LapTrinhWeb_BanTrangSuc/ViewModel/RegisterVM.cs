using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Project_LapTrinhWeb_BanTrangSuc.ViewModel
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Username connot be blank!")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Full name connot be blank!")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Password connot be blank!")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Confirm password connot be blank!")]
        [Compare("Password", ErrorMessage = "Confirm password does not match the password!")]
        public string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Email connot be blank!")]
        [EmailAddress(ErrorMessage = "Invalid email format!")]
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }

    }
}