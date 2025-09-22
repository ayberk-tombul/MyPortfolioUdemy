using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.ViewComponents
{
    public class _PortfolioComponentPartial : ViewComponent
    {
        
        public IViewComponentResult Invoke()
        {
           
            return View();
        }
    }
}
