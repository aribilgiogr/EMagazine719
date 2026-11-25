using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace PL.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService service;
        private readonly IWebHostEnvironment env;

        public AccountController(IUserService service, IWebHostEnvironment env)
        {
            this.service = service;
            this.env = env;
        }

        public IActionResult Index()
        {
            return View(service.GetUsers());
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await service.RegisterAsync(model, Path.Combine(env.WebRootPath, "uploads"));
                if (reply.IsSuccess)
                {
                    return RedirectToAction("index");
                }
                if (reply.Errors != null)
                {
                    foreach (var err in reply.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err);
                    }
                }
            }
            return View(model);
        }
    }
}
