using ClassLibrary.Interface;
using ClassLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Controllers
{
    public class UserDetailsController : Controller
    {

        public readonly iUserDetails _userDetails;

        public UserDetailsController(iUserDetails userDetails)
        {
            _userDetails = userDetails;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userDetails.GetUsersList();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDetails userDetail)
        {
            if (ModelState.IsValid)
            {
                await _userDetails.AddUser(userDetail);
                return RedirectToAction("Index");
            }
            return View(userDetail);
        }

        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserDetails userDetail)
        {
            if (ModelState.IsValid)
            {
                await _userDetails.EditUser(userDetail);
                return RedirectToAction("Index");
            }

            return View(userDetail);
        }


    }
}
