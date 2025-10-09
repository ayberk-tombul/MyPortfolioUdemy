using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.Controllers
{
    public class ExperienceController : Controller
    {
		MyPortfolioContext portfolioContext = new MyPortfolioContext();
		public IActionResult ExperienceList()
        {
            var values = portfolioContext.Experiences.ToList();
			return View(values);
        }
    }
}
