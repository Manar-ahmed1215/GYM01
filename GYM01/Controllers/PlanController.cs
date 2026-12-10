using GYM01.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM01.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext dbContext = new();
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult>Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
