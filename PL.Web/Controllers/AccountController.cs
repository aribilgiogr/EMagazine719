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

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (ModelState.IsValid)
            {
                var reply = await service.LoginAsync(model);
                if (reply.IsSuccess)
                {
                    // Javascript veya benzer yapılar üzeridnen teyit edebilmek amacıyla browser'a veri yazacağız (cookie)
                    Response.Cookies.Append("user_data", model.Email, new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddHours(24),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict
                    });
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

        [HttpPost]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("user_data", new CookieOptions { Path = "/", Secure = true });
            return RedirectToAction("index");
        }
    }
}
