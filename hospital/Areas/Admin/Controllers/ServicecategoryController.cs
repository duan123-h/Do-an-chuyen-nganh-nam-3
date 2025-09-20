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
    public class ServicecategoryController : Controller
    {
        private readonly ILogger<ServicecategoryController> _logger;
        private readonly HospitalContext _context;
        public ServicecategoryController(ILogger<ServicecategoryController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tblservicecategories.ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item=_context.Tblservicecategories.First(s=>s.Servicecategoryid==id);
                _context.Tblservicecategories.Remove(item);
                _context.SaveChanges();
				return RedirectToAction("index",new { area = "Admin" });
			}
			catch 
            {
				return RedirectToAction("index",new { area = "Admin" });
			}
        }
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Tblservicecategory b)
        {
            try
            {
                _context.Tblservicecategories.Add(b);
                _context.SaveChanges();
                return RedirectToAction("index",new { area = "Admin" });
            }
            catch 
            {
                return RedirectToAction("index",new { area = "Admin" });
            }
        }
        public IActionResult Edit(int? id)
        {
            var item=_context.Tblservicecategories.FirstOrDefault(s=>s.Servicecategoryid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblservicecategory b)
        {
            try
            {
                _context.Tblservicecategories.Update(b);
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
        public IActionResult Isactive(int id)
        {
            try
            {
                var item = _context.Tblservicecategories.First(tg => tg.Servicecategoryid == id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
				return Redirect("/Admin/Servicecategory");
            }
            catch 
            {
                return Redirect("/Admin/Servicecategory");
            }
        }
    }
}