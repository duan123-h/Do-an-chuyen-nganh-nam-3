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
    public class BlogController : Controller
    {
        private readonly ILogger<BlogController> _logger;
        private readonly HospitalContext _context;
        public BlogController(ILogger<BlogController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tblblogs.Include(b=>b.User).ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item = _context.Tblblogs.First(tg => tg.Blogid == id);
                _context.Tblblogs.Remove(item);
                _context.SaveChanges();
				return Redirect("/Admin/Blog");
			}
			catch
            {
				return Redirect("/Admin/Blog");
			}
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Tblblog a)
        {
            try
            {
                var id= int.Parse(HttpContext.User.FindFirst("userid")!.Value);
                a.Userid=id;
                _context.Tblblogs.Add(a);
                _context.SaveChanges();
                return Redirect("/Admin/Blog");
            }
            catch
            {
                return Redirect("/Admin/Blog");
            }
        }
        public IActionResult Edit(int id)
        {
            var item = _context.Tblblogs.FirstOrDefault(s=>s.Blogid==id);
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblblog b)
        {
            try
            {
                var id= int.Parse(HttpContext.User.FindFirst("userid")!.Value);
                var userName = User.FindFirst(ClaimTypes.Name)?.Value;
                b.Userid=id;
                b.Createddate=DateTime.Now;
               _context.Tblblogs.Update(b);
                _context.SaveChanges();
               TempData["SuccessMessage"] = "Dữ liệu đã được cập nhật thành công!";
               TempData["Success"] = true;
                return RedirectToAction("index");
            }
            catch
            {
                TempData["SuccessMessage"] = "Dữ liệu không được cập nhật thành công!";
                TempData["Success"] = false;
                return RedirectToAction("index");
            }
        }
        public IActionResult Isactive(int id)
        {
            try
            {
               var item = _context.Tblblogs.First(tg => tg.Blogid == id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
                return Redirect("/Admin/Blog");
            }
            catch
            {
                return Redirect("/Admin/Blog");
            }
        }
    }
}