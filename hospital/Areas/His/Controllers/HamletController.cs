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
    public class HamletController : Controller
    {
        private readonly ILogger<HamletController> _logger;
        private readonly HospitalContext _context;
        public HamletController(ILogger<HamletController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
         [Route("Api/Hamlet/Getinformation/{id}")]
        public IActionResult Getinformation(int ?id)
        {
            if(id == null){
                return NotFound();
            }
            var query = _context.Tblhamlets.Where(p=>p.Communeid==id).ToList();
            if(query==null){
                return NotFound();
            }
            return Ok(query);
        }
    }
}