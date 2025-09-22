using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.ViewComponents
{
    public class _AboutComponentPartial : ViewComponent
    {
        MyPortfolioContext portolioContext = new MyPortfolioContext();
        public IViewComponentResult Invoke()
        {
            ViewBag.aboutTitle = portolioContext.Abouts.Select(x =>x.Title).FirstOrDefault();
            ViewBag.aboutDescription = portolioContext.Abouts.Select(x => x.Details).FirstOrDefault();
            ViewBag.aboutSubDescription = portolioContext.Abouts.Select(x => x.SubDescripton).FirstOrDefault();
            return View();
        }
    }
}
