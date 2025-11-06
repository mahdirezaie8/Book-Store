using Book_Store._1.Domain.Contact.IServices;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Enums;
using Book_Store.Domain.Servicies;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers
{
    public class AccountController : Controller
    {
        IUserService userService=new UserService();
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginDto loginDto)
        {
            var user=userService.Login(loginDto.Username,loginDto.Password);
            if (user.Data != null&&user.Data.Role==RoleEnum.Admin&&user.Data.IsActive==true)
            {
                return RedirectToAction("Home", "Admin");
            }
            else if(user.Data != null && user.Data.Role == RoleEnum.NormalUser&& user.Data.IsActive == true)
            {
                return RedirectToAction("index", "Home");
            }
            else
            {
                ViewBag.error=user.Message;
                return View("Login");
            }
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(UserRegisterDto userRegister)
        {
           var success= userService.Register(userRegister);
            return RedirectToAction("Login", "Account");
        }
    }
}
