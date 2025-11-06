using Book_Store._1.Domain.Contact.IServices;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Servicies;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers
{
    public class AdminController : Controller
    {
        IUserService userService=new UserService();
        public IActionResult Home()
        {
            return View();
        }
        public IActionResult Users()
        {
            var users=userService.GetShowUsers();
            return View(users);
        }
        [HttpGet]
        public IActionResult DeleteUser(int id)
        {
            var success = userService.Delete(id);
            return RedirectToAction("Users");
        }
        public IActionResult ToggleUser(int id)
        {
            var success=userService.ToggleActive(id);
            return RedirectToAction("Users");
        }
        [HttpGet]
        public IActionResult UpdateUser(int id)
        {
            var user=userService.GetUserForUpdate(id);
            return View(user);
        }
        [HttpPost]
        public IActionResult UpdateUser(UpdateUserDto updateUserDto)
        {
            var success = userService.UpdateUser(updateUserDto, updateUserDto.Id);
            return RedirectToAction("Users");
        }
    }
}
