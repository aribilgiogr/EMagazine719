using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using PL.Web.Models;

namespace PL.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ICategoryService categoryService;

        public DashboardController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Categories(int? id = null)
        {
            var model = new CategoriesViewModel
            {
                Categories = categoryService.GetList(false),
            };

            if (id != null)
            {
                model.EditCategory = categoryService.GetForEdit((int)id);
            }

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory([Bind(Prefix = "NewCategory")] NewCategoryDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await categoryService.CreateAsync(model);
                if (reply.IsSuccess)
                {
                    return RedirectToAction("categories");
                }
                if (reply.Errors != null)
                {
                    foreach (var err in reply.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err);
                    }
                }
            }
            var return_model = new CategoriesViewModel
            {
                Categories = categoryService.GetList(false),
            };
            return View("categories", return_model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, [Bind(Prefix = "EditCategory")] EditCategoryDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await categoryService.UpdateAsync(id, model);
                if (reply.IsSuccess)
                {
                    return RedirectToAction("categories");
                }
                if (reply.Errors != null)
                {
                    foreach (var err in reply.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err);
                    }
                }
            }
            var return_model = new CategoriesViewModel
            {
                Categories = categoryService.GetList(false),
            };
            return View("categories", return_model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var reply = await categoryService.DeleteAsync(id);
            if (reply.IsSuccess)
            {
                return RedirectToAction("categories");
            }
            if (reply.Errors != null)
            {
                foreach (var err in reply.Errors)
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            var return_model = new CategoriesViewModel
            {
                Categories = categoryService.GetList(false),
            };
            return View("categories", return_model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleCategory(int id)
        {
            var reply = await categoryService.ToggleAsync(id);
            if (reply.IsSuccess)
            {
                return RedirectToAction("categories");
            }
            if (reply.Errors != null)
            {
                foreach (var err in reply.Errors)
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            var return_model = new CategoriesViewModel
            {
                Categories = categoryService.GetList(false),
            };
            return View("categories", return_model);
        }
    }
}
