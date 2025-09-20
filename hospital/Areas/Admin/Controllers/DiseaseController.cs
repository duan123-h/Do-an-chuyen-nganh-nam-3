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
    public class DiseaseController : Controller
    {
        private readonly ILogger<DiseaseController> _logger;
        private readonly HospitalContext _context;

        public DiseaseController(ILogger<DiseaseController> logger,HospitalContext context)
        {
           _context=context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var query=_context.Tbldiseases.Include(s=>s.Diseasegroup).ToList();
            return View(query);
        }
        public IActionResult Create()
        {
            var query=_context.Tbldiseasegroups.ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tbldisease p)
        {
           _context.Tbldiseases.Add(p);
           _context.SaveChanges();
            return RedirectToAction("index",new {area="admin"});
        }
        public IActionResult Edit(int? id)
        {
           var item=_context.Tbldiseases.FirstOrDefault(d=>d.Diseaseid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            ViewBag.diseasegroups=_context.Tbldiseasegroups.ToList();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbldisease p)
        {
            try
            {
                _context.Tbldiseases.Update(p);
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
                var item=_context.Tbldiseases.First(s=>s.Diseaseid==id);
                _context.Tbldiseases.Remove(item);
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