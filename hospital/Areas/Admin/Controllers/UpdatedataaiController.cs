using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace hospital.Areas.Admin.Controllers
{
     [Area("Admin")]
      [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
    public class UpdatedataaiController : Controller
    {
        private readonly ILogger<UpdatedataaiController> _logger;
        private readonly HospitalContext _context;
        public UpdatedataaiController(ILogger<UpdatedataaiController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}