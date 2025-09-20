using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace hospital.Areas.His.Controllers
{
    [Area("His")]
     [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
    public class SettingController : Controller
    {
        private readonly ILogger<SettingController> _logger;
        private readonly HospitalContext _context;
        public SettingController(ILogger<SettingController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
        public IActionResult Setuppatientclinic()
        {
            var id= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
            var query = _context.Tbloutpatientclinics.Where(p=>p.Departmentid==id&&p.Isactive==true).ToList();
            return View(query);
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
        [HttpPost]
        public IActionResult Setuppatientclinic(int patientclinicid)
        {
            HttpContext.Session.SetInt32("patientclinicid", patientclinicid);
            return RedirectToAction("Index", "Home", new { area = "His" });
        }
        
    }
}