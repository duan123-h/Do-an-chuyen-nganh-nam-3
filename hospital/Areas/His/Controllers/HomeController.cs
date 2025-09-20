using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DO_AN_WEB_THUE_SACH.Areas.His.Controllers
{
    [Area("His")]
    [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HospitalContext _context;
        public HomeController(ILogger<HomeController> logger,HospitalContext context)
        {
            _logger = logger;
            _context=context;
        }

        public IActionResult Index()
        {
            var id = HttpContext.Session.GetInt32("patientclinicid");
            var query=_context.Tbloutpatientclinics.FirstOrDefault(p=>p.Outpatientclinicid==id);
            return View(query);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}