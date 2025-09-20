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
    public class DoctorController : Controller
    {
        private readonly ILogger<DoctorController> _logger;
        private readonly HospitalContext _context;
        public DoctorController(ILogger<DoctorController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Tbldoctor user,string ReturnUrl)
        {
            // var query=await UserModel.GetOne(user.Username,user.Password);
            var query=await _context.Tbldoctors.FirstOrDefaultAsync(u=>u.Username==user.Username&&u.Password==user.Password);
            if(query!=null){
                var claims=new List<Claim>{
                    new Claim(ClaimTypes.Name,query.Fullname),
                    new Claim("Departmentid",query.Departmentid.ToString()),
                    new Claim("Doctorid",query.Doctorid.ToString()),

                };
                var identity= new ClaimsIdentity(claims,"HisCookieAuthentication");
                var principal=new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync("HisCookieAuthentication", principal);
                TempData["SuccessMessage"] = "Đăng nhập thành công!";
                TempData["Success"] = true;
               
                if(ReturnUrl==null){
                    return RedirectToAction("Setuppatientclinic","Setting",new{area ="His"});
                }
                return Redirect(ReturnUrl);
            }
            TempData["SuccessMessage"] = "Đăng nhập không thành công!";
            TempData["Success"] = false;
            return RedirectToAction("Login",new{area ="His"});
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("HisCookieAuthentication");
            TempData["SuccessMessage"] = "Đăng xuất thành công!";
            TempData["Success"] = true;
            HttpContext.Session.Clear();
            return RedirectToAction("Login",new{area ="His"});
        }
    }
}