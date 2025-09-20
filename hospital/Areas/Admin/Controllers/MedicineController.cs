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
    // [Route("{area:exists}/Book")]
    public class MedicineController : Controller
    {
        private readonly ILogger<MedicineController> _logger;
        private readonly HospitalContext _context;

        public MedicineController(ILogger<MedicineController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query=_context.Tblmedicines.Include(s=>s.Dosageform).ToList();
            return View(query);
        }
        public IActionResult Create()
        {
            var query=_context.Tbldosageforms.ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tblmedicine p)
        {
           _context.Tblmedicines.Add(p);
           _context.SaveChanges();
            return RedirectToAction("index",new {area="admin"});
        }
        public IActionResult Edit(int? id)
        {
           var item=_context.Tblmedicines.Include(m=>m.Dosageform).FirstOrDefault(d=>d.Medicineid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            ViewBag.DosageForms=_context.Tbldosageforms.ToList();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblmedicine p)
        {
            try
            {
                _context.Tblmedicines.Update(p);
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
                var item=_context.Tblmedicines.First(s=>s.Medicineid==id);
                _context.Tblmedicines.Remove(item);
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