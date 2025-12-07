using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialNetworkProjectLesson17.Data;
using SocialNetworkProjectLesson17.Entities;
using SocialNetworkProjectLesson17.Models;
using SocialNetworkProjectLesson17.Services;

namespace SocialNetworkProjectLesson17.Controllers;
public class AccountController : Controller
{
    private readonly UserManager<CustomIdentityUser> _userManager;
    private readonly RoleManager<CustomIdentityRole> _roleManager;
    private readonly SignInManager<CustomIdentityUser> _signInManager;

    private readonly SocialNetworkDBContext _context;
    private readonly IImageService _imageService;

    // parametric constructor for injecting : 
    public AccountController(UserManager<CustomIdentityUser> userManager, RoleManager<CustomIdentityRole> roleManager, SignInManager<CustomIdentityUser> signInManager, SocialNetworkDBContext context,IImageService imageService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _signInManager = signInManager;
        _context = context;
        _imageService = imageService;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (model.File != null) { 
                model.ImageUrl = await _imageService.SaveFileAsync(model.File);
            }
            CustomIdentityUser user = new CustomIdentityUser { UserName = model.Username, Email = model.Email, ImageUrl = model.ImageUrl };
            IdentityResult result = await _userManager.CreateAsync(user,model.Password);
            if (result.Succeeded) { 
                if(!await _roleManager.RoleExistsAsync("Admin"))
                {
                    CustomIdentityRole role = new CustomIdentityRole
                    {
                        Name = "Admin",
                    };
                    IdentityResult roleResult = await _roleManager.CreateAsync(role);
                    if (!roleResult.Succeeded)
                    {
                        ModelState.AddModelError("", "We can not add this role !");
                    }
                }
            }
            await _userManager.AddToRoleAsync(user, "Admin");
            return RedirectToAction("Login","Account");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe,false);
            if (result.Succeeded) {
                var user = await _context.Users.SingleOrDefaultAsync(u => u.UserName == model.Username);
                user.IsOnline = true;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index","Home");

        }
        ModelState.AddModelError("", "Invalid Login !");
        return View(model);
    }

    public async Task<IActionResult> LogOut()
    {
        var user = await _userManager.GetUserAsync(HttpContext.User);
        user.DisconnectTime = DateTime.Now;
        user.IsOnline = false;
        await _context.SaveChangesAsync();
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login","Account");
    }
}
