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
    public class OutpatientclinicController : Controller
    {
        private readonly ILogger<OutpatientclinicController> _logger;
        private readonly HospitalContext _context;
        public OutpatientclinicController(ILogger<OutpatientclinicController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Index(string search)
        {
            var query = _context.Tbloutpatientclinics.Include(o=>o.Department).ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item=_context.Tbloutpatientclinics.First(s=>s.Outpatientclinicid==id);
                _context.Tbloutpatientclinics.Remove(item);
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
            var query=_context.Tbldepartments.ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tbloutpatientclinic b)
        {
            try
            {
                _context.Tbloutpatientclinics.Add(b);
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
            var item=_context.Tbloutpatientclinics.FirstOrDefault(d=>d.Outpatientclinicid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            ViewBag.departments=_context.Tbldepartments.ToList();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbloutpatientclinic s)
        {
            try
            {
                _context.Tbloutpatientclinics.Update(s);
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
                var item = _context.Tbloutpatientclinics.First(tg => tg.Outpatientclinicid == id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
				 return RedirectToAction("index",new { area = "Admin" });
            }
            catch 
            {
                 return RedirectToAction("index",new { area = "Admin" });
            }
        }
    }
}