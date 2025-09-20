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

namespace hospital.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly ILogger<UserController> _logger;
        private readonly HospitalContext _context;
        public UserController(ILogger<UserController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Index()
        {
            var query = _context.Tblusers.ToList();
            return View(query);
        }
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Delete(int id)
        {
            try
            {
                var item = _context.Tblusers.First(tg => tg.Userid == id);
                _context.Tblusers.Remove(item);
                _context.SaveChanges();
				return Redirect("/Admin/User");
			}
			catch 
            {
				return Redirect("/Admin/User");
			}
        }
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Create()
        {

            return View();
        }
        
        [HttpPost]
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Create(Tbluser b)
        {
            try
            {
               _context.Tblusers.Add(b);
                _context.SaveChanges();
                return Redirect("/Admin/User");
            }
            catch 
            {
                return Redirect("/Admin/User");
            }
        }
        [HttpGet]
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Edit(int id)
        {
            var item = _context.Tblusers.FirstOrDefault(s=>s.Userid==id);
            return View(item);
        }
        [HttpPost]
         [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
        public IActionResult Edit(Tbluser b)
        {
            try
            {
               _context.Tblusers.Update(b);
                _context.SaveChanges();
                return Redirect("/Admin/User");
            }
            catch 
            {
                return Redirect("/Admin/User");
            }
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Tbluser user,string ReturnUrl)
        {
            // var query=await UserModel.GetOne(user.Username,user.Password);
            var query=await _context.Tblusers.FirstOrDefaultAsync(u=>u.Username==user.Username&&u.Password==user.Password);
            if(query!=null){
                var claims=new List<Claim>{
                    new Claim(ClaimTypes.Name,query.Name),
                    new Claim("Roleid",query.Roleid.ToString()),
                    new Claim("userid",query.Userid.ToString()),

                };
                var identity= new ClaimsIdentity(claims,"AdminCookieAuthentication");
                var principal=new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync("AdminCookieAuthentication", principal);
                TempData["SuccessMessage"] = "Đăng nhập thành công!";
                TempData["Success"] = true;
               
                if(ReturnUrl==null){
                    return RedirectToAction("index","Book",new{area ="Admin"});
                }
                return Redirect(ReturnUrl);
            }
            TempData["SuccessMessage"] = "Đăng nhập không thành công!";
            TempData["Success"] = false;
            return RedirectToAction("Login",new{area ="Admin"});
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminCookieAuthentication");
            TempData["SuccessMessage"] = "Đăng xuất thành công!";
            TempData["Success"] = true;
            return RedirectToAction("Login",new{area ="Admin"});
        }
    }
}