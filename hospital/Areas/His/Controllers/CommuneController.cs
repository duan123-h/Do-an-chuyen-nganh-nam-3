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
    public class CommuneController : Controller
    {
        private readonly ILogger<CommuneController> _logger;
        private readonly HospitalContext _context;
        public CommuneController(ILogger<CommuneController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
         [Route("Api/Commune/Getinformation/{id}")]
        public IActionResult Getinformation(int ?id)
        {
            if(id == null){
                return NotFound();
            }
            var query = _context.Tblcommunes.Where(p=>p.Districtid==id).ToList();
            if(query==null){
                return NotFound();
            }
            return Ok(query);
        }
    }
}