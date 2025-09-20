using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using hospital.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace hospital.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
    public class RoomtypeController : Controller
    {
        private readonly ILogger<RoomtypeController> _logger;
        private readonly HospitalContext _context;
        public RoomtypeController(ILogger<RoomtypeController> logger,HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }

        public IActionResult Index(string search)
        {
            var query=_context.Tblroomtypes.ToList();
            return View(query);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Tblroomtype p)
        {
            try
            {
                _context.Tblroomtypes.Add(p);
                _context.SaveChanges();
                return RedirectToAction("index",new {area="admin"});
            }
            catch 
            {
                return RedirectToAction("index",new {area="admin"});
            }
        }
        public IActionResult Edit(int? id)
        {
            var item=_context.Tblroomtypes.FirstOrDefault(d=>d.Roomtypeid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblroomtype p)
        {
            try
            {
                _context.Tblroomtypes.Update(p);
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
                var item=_context.Tblroomtypes.First(s=>s.Roomtypeid==id);
                _context.Tblroomtypes.Remove(item);
                _context.SaveChanges();
				return RedirectToAction("index",new { area = "Admin" });
			}
			catch 
            {
				return RedirectToAction("index",new { area = "Admin" });
			}
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}