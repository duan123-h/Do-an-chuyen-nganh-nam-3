using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace hospital.Areas.His.Controllers
{
    [Area("His")]
    public class PatientController : Controller
    {
        private readonly ILogger<PatientController> _logger;
        private readonly HospitalContext _context;
        public PatientController(ILogger<PatientController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
        [Route("Api/Patient/Getinformation/{id}")]
        public IActionResult Getinformation(string ?id)
        {
            if(string.IsNullOrEmpty(id)){
                return NotFound();
            }
            var query = _context.Tblpatients.FirstOrDefault(p=>p.Personalid==id);
            if(query==null){
                return NotFound();
            }
            return Ok(query);
        }
    }
}