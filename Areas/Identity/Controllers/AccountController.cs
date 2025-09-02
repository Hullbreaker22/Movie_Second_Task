using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MyCeima.Models;
using System.Threading.Tasks;

namespace MyCeima.Areas.Identity.Controllers
{
    [Area(SD.IdentityArea)]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            CustomVM custom = new CustomVM();

            return View(custom);
        }
        [HttpPost]
        public async Task<IActionResult> Index(CustomVM CustomVM)
        {
            if (!ModelState.IsValid)
            {
                return View(CustomVM);
            }

            ApplicationUser application = CustomVM.Adapt<ApplicationUser>();

           var results = await _userManager.CreateAsync(application, CustomVM.PasswordHash);
           
            if(!results.Succeeded)
            {
                foreach (var item in results.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
                return View(CustomVM);                
            }

            return RedirectToAction("Index", "Home", new { area = "Customer" });


            
        }
    }
}
