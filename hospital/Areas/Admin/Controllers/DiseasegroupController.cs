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
    public class DiseasegroupController : Controller
    {
        private readonly ILogger<DiseasegroupController> _logger;
        private readonly HospitalContext _context;
        public DiseasegroupController(ILogger<DiseasegroupController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tbldiseasegroups.ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item=_context.Tbldiseasegroups.First(s=>s.Diseasegroupid==id);
                _context.Tbldiseasegroups.Remove(item);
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
        public IActionResult Create(Tbldiseasegroup b)
        {
            try
            {
                _context.Tbldiseasegroups.Add(b);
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
            var item=_context.Tbldiseasegroups.FirstOrDefault(s=>s.Diseasegroupid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbldiseasegroup b)
        {
            try
            {
                _context.Tbldiseasegroups.Update(b);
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