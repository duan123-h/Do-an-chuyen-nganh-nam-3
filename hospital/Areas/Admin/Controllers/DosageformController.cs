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
    public class DosageformController : Controller
    {
        private readonly ILogger<DosageformController> _logger;
        private readonly HospitalContext _context;
        public DosageformController(ILogger<DosageformController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tbldosageforms.OrderBy(d=>d.Dosageformid).ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item=_context.Tbldosageforms.First(s=>s.Dosageformid==id);
                _context.Tbldosageforms.Remove(item);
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
        public IActionResult Create(Tbldosageform b)
        {
            try
            {
                _context.Tbldosageforms.Add(b);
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
            var item=_context.Tbldosageforms.FirstOrDefault(s=>s.Dosageformid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbldosageform b)
        {
            try
            {
                _context.Tbldosageforms.Update(b);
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
    }
}