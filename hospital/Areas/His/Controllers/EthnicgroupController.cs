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
    public class EthnicgroupController : Controller
    {
        private readonly ILogger<EthnicgroupController> _logger;
        private readonly HospitalContext _context;
        public EthnicgroupController(ILogger<EthnicgroupController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
         [Route("Api/Ethnicgroup/Getinformation/")]
        public IActionResult Getinformation()
        {
            var query = _context.Tblethnicgroups.ToList();
            if(query.Count==0){
                return NotFound();
            }
            return Ok(query);
        }
    }
}