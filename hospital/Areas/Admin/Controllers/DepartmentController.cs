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
    public class DepartmentController : Controller
    {
        private readonly ILogger<DepartmentController> _logger;
        private readonly HospitalContext _context;
        public DepartmentController(ILogger<DepartmentController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tbldepartments.ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item = _context.Tbldepartments.First(d=>d.Departmentid==id);
                _context.Tbldepartments.Remove(item);
                _context.SaveChanges();
				return Redirect("/Admin/Department");
			}
			catch
            {
				return Redirect("/Admin/Department");
			}
        }
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(Tbldepartment b)
        {
            try
            {
                _context.Tbldepartments.Add(b);
                _context.SaveChanges();
                return Redirect("/Admin/Department");
            }
            catch
            {
                return Redirect("/Admin/Department");
            }
        }
        public IActionResult Edit(int? id)
        {
            var item=_context.Tbldepartments.FirstOrDefault(d=>d.Departmentid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbldepartment b)
        {
            try
            {
                _context.Tbldepartments.Update(b);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Dữ liệu đã được cập nhật thành công!";
                TempData["Success"] = true;
                return RedirectToAction("index");
            }
            catch
            {
                return RedirectToAction("index");
            }
        }
    }
}