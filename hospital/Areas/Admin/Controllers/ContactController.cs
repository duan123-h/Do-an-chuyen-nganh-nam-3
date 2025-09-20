using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace hospital.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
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
            var query = _context.TblContacts.ToList();
            return View(query);
        }
        public IActionResult Detail(int? id)
        {
            var query=_context.TblContacts.FirstOrDefault(a=>a.ContactId==id);
            if (query == null)
            {
                return NotFound();
            }
            query.IsRead=1;
            _context.SaveChanges();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            var item = _context.TblContacts.First(lg => lg.ContactId == id);
            _context.TblContacts.Remove(item);
            _context.SaveChanges();
            return RedirectToAction("index",new {area="admin"});
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}