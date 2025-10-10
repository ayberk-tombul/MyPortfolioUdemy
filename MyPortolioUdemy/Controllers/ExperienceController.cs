using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;
using MyPortolioUdemy.DAL.Entities;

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

		[HttpGet]
		public IActionResult CreateExperience()
		{
			return View();
		}

		[HttpPost]
		public IActionResult CreateExperience(Experience experience)
		{
			portfolioContext.Experiences.Add(experience);
			portfolioContext.SaveChanges();
			return RedirectToAction("ExperienceList");
		}
	}
}
