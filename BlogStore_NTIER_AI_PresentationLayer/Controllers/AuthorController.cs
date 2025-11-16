using BlogStore_NTIER_AI_BusinessLayer.Abstract;
using BlogStore_NTIER_AI_EntityLayer.Entities;
using BlogStore_NTIER_AI_PresentationLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BlogStore_NTIER_AI_PresentationLayer.Controllers
{
    [Authorize]
    public class AuthorController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IArticleService _articleService;
        private readonly ICategoryService _categoryService;
        public AuthorController(UserManager<AppUser> userManager, IArticleService articleService, ICategoryService categoryService)
        {
            _userManager = userManager;
            _articleService = articleService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userProfile = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.name = userProfile.Name;
            ViewBag.surname = userProfile.Surname;
            ViewBag.username = userProfile.UserName;
            ViewBag.imageurl = userProfile.ImageUrl;
            ViewBag.email = userProfile.Email;
            ViewBag.id = userProfile.Id;
            ViewBag.description = userProfile.Description;
            return View(userProfile);

        }

        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user == null)
                return NotFound();

            return View(user);
           
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(AppUser updatedUser,/* string profileImageUrl,*/ string newPassword)
        {
            //var user = await _userManager.FindByNameAsync(User.Identity.Name);
            //if (user == null)
            //    return NotFound();

            //user.Name = updatedUser.Name;
            //user.Surname = updatedUser.Surname;
            //user.UserName = updatedUser.UserName;
            //user.Email = updatedUser.Email;

            //if (!string.IsNullOrEmpty(newPassword))
            //{
            //    var hasPassword = await _userManager.HasPasswordAsync(user);
            //    if (hasPassword)
            //    {
            //        var removeResult = await _userManager.RemovePasswordAsync(user);
            //        if (!removeResult.Succeeded)
            //        {
            //            foreach (var error in removeResult.Errors)
            //            {
            //                ModelState.AddModelError(string.Empty, error.Description);
            //            }
            //            return View("Profile", user);
            //        }
            //    }


            //    var addResult = await _userManager.AddPasswordAsync(user, newPassword);
            //    if (!addResult.Succeeded)
            //    {
            //        foreach (var error in addResult.Errors)
            //            ModelState.AddModelError(string.Empty, error.Description);
            //        return View("Profile", user);
            //    }
            //}

            //var result = await _userManager.UpdateAsync(user);
            //if (result.Succeeded)
            //{
            //    TempData["SuccessMessage"] = "Profile information updated successfully!";
            //    return RedirectToAction("UserLogin", "Login");
            //}

            //else
            //{
            //    foreach (var error in result.Errors)
            //        ModelState.AddModelError(string.Empty, error.Description);

            //    return View("Profile", user);
            //}




            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user == null)
                return NotFound();

            user.Name = updatedUser.Name;
            user.Surname = updatedUser.Surname;
            user.Email = updatedUser.Email;
            user.Description = updatedUser.Description;
            user.ImageUrl = updatedUser.ImageUrl;

            // If password change
            if (!string.IsNullOrEmpty(newPassword))
            {
                var remove = await _userManager.RemovePasswordAsync(user);
                if (!remove.Succeeded) return View(user);

                var add = await _userManager.AddPasswordAsync(user, newPassword);
                if (!add.Succeeded) return View(user);
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Profile updated successfully!";   // ⭐ MESAJ BURADA
                return RedirectToAction("UpdateProfile");                       // ⭐ BURAYA DÖNÜR
            }

            return View(user);



        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (result.Succeeded)
                ViewBag.Message = "Password changed successfully.";
            else
                ViewBag.Error = "Password change failed!";

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> CreateArticle()
        {
            List<SelectListItem> values = (from x in _categoryService.TGetAll()
                                           select new SelectListItem
                                           {
                                               Text = x.CategoryName,
                                               Value = x.CategoryId.ToString()
                                           }).ToList();
            ViewBag.v = values;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateArticle(Article article)
        {
            var userProfile = await _userManager.FindByNameAsync(User.Identity.Name);
            article.AppUserId = userProfile.Id;
            article.CreatedDate = DateTime.Now;
            article.Slug = article.Title.Replace(" ", "-").ToLower();

            _articleService.TInsert(article);
            return RedirectToAction("Index", "Default");

        }

        public async Task<IActionResult> MyArticleList()
        {
            var userProfile = await _userManager.FindByNameAsync(User.Identity.Name);
            var articles = _articleService.TGetArticlesByAppUser(userProfile.Id);
            return View(articles);
        }



    }
}