using hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
namespace hospital.Controllers
{
	public class ContactController : Controller
	{
		private readonly ILogger<ContactController> _logger;
		private readonly HospitalContext _context;
		public ContactController(ILogger<ContactController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }

		public IActionResult Index()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Create(TblContact contact)
		{			
			try
			{
				contact.CreatedDate = DateTime.Now;
				_context.TblContacts.Add(contact);
				_context.SaveChanges();
				return Json(new { status = true });
			}
			catch
			{
				return Json(new { status = false });
			}

		}
	}
}
