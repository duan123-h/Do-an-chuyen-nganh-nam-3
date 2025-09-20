using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
    public class RoomController : Controller
    {
        private readonly ILogger<RoomController> _logger;
        private readonly HospitalContext _context;

        public RoomController(ILogger<RoomController> logger,HospitalContext context)
        {
           _context=context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var query=_context.Tblrooms.Include(s=>s.Department).Include(s=>s.Roomtype).ToList();
            return View(query);
        }
        public IActionResult Create()
        {
            ViewBag.departments=_context.Tbldepartments.ToList();
            ViewBag.roomtypes=_context.Tblroomtypes.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Tblroom p)
        {
           _context.Tblrooms.Add(p);
           _context.SaveChanges();
            return RedirectToAction("index",new {area="admin"});
        }
        public IActionResult Edit(int? id)
        {
           var item=_context.Tblrooms.FirstOrDefault(d=>d.Roomid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            ViewBag.departments=_context.Tbldepartments.ToList();
            ViewBag.roomtypes=_context.Tblroomtypes.ToList();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblroom p)
        {
            try
            {
                _context.Tblrooms.Update(p);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Dữ liệu đã được cập nhật thành công!";
                TempData["Success"] = true;
                return RedirectToAction("index",new { area = "Admin" });
            }
            catch 
            {
                return RedirectToAction("index",new { area = "Admin" });
            }
        }
        public IActionResult Delete(int id)
        {
           try
            {
                var item=_context.Tblrooms.First(s=>s.Roomid==id);
                _context.Tblrooms.Remove(item);
                _context.SaveChanges();
				return RedirectToAction("index",new { area = "Admin" });
			}
			catch 
            {
				return RedirectToAction("index",new { area = "Admin" });
			}
        }
        public IActionResult Isactive(int id)
        {
            try
            {
                var item = _context.Tblrooms.First(tg => tg.Roomid == id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
				return RedirectToAction("index",new {area="admin"});
            }
            catch 
            {
                return RedirectToAction("index",new {area="admin"});
            }
            
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}