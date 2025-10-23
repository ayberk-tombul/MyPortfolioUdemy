using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.Controllers
{
	public class MessageController : Controller
	{
		MyPortfolioContext _context = new MyPortfolioContext();
		public IActionResult Inbox()
		{
			var values = _context.Messages.ToList();
			return View(values);
		}
		public IActionResult ChangeIsReadToTrue(int id)
		{
			var message = _context.Messages.Find(id);
			message.IsRead = true;
			_context.SaveChanges();
			return RedirectToAction("Inbox");
		}
		public IActionResult ChangeIsReadToFalse(int id)
		{
			var message = _context.Messages.Find(id);
			message.IsRead = false;
			_context.SaveChanges();
			return RedirectToAction("Inbox");
		}

		public IActionResult DeleteMessage(int id)
		{
			var message = _context.Messages.Find(id);
			_context.Messages.Remove(message);
			_context.SaveChanges();
			return RedirectToAction("Inbox");
		}

		public IActionResult MessageDetails(int id)
		{
			var values = _context.Messages.Find(id);
			return View(values);
		}	
	}
}
