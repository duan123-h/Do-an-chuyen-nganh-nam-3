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
    public class ProvinceController : Controller
    {
        private readonly ILogger<ProvinceController> _logger;
        private readonly HospitalContext _context;
        public ProvinceController(ILogger<ProvinceController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [Route("Api/Province/Getinformation/")]
        public IActionResult Getinformation()
        {
            var query = _context.Tblprovinces.ToList();
            if(query.Count()==0){
                return NotFound();
            }
            return Ok(query);
        }
    }
}