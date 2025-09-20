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
    public class ServiceController : Controller
    {
        private readonly ILogger<ServiceController> _logger;
        private readonly HospitalContext _context;

        public ServiceController(ILogger<ServiceController> logger,HospitalContext context)
        {
           _context=context;
            _logger = logger;
        }

        public IActionResult Index(string search)
        {
            var query=_context.Tblservices.Include(s=>s.Servicecategory).Include(c=>c.Tblservicelocations).ThenInclude(c=>c.Outpatientclinic).ToList();
            return View(query);
        }


        public IActionResult Create()
        {
            var query=_context.Tblservicecategories.ToList();
            ViewBag.Outpatientclinic=_context.Tbloutpatientclinics.ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tblservice p,int[] outpatientclinicid)
        {
           _context.Tblservices.Add(p);
           _context.SaveChanges();
            foreach(var i in outpatientclinicid){
                var item=new Tblservicelocation{Serviceid=p.Serviceid,Outpatientclinicid=i};
                _context.Tblservicelocations.Add(item);
            }
            _context.SaveChanges();
            return RedirectToAction("index",new {area="admin"});
        }
        public IActionResult Edit(int? id)
        {
           var item=_context.Tblservices.Include(c=>c.Tblservicelocations).FirstOrDefault(d=>d.Serviceid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            ViewBag.servicecategories=_context.Tblservicecategories.ToList();
            ViewBag.Outpatientclinic=_context.Tbloutpatientclinics.ToList();
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblservice p,int[] outpatientclinicid)
        {
            try
            {
                _context.Tblservices.Update(p);
                var item=_context.Tblservicelocations.Where(bc=>bc.Serviceid==p.Serviceid);
                _context.Tblservicelocations.RemoveRange(item);
               foreach(var i in outpatientclinicid){
                    var item2=new Tblservicelocation{Serviceid=p.Serviceid,Outpatientclinicid=i};
                    _context.Tblservicelocations.Add(item2);
                }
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
                var item=_context.Tblservices.First(s=>s.Serviceid==id);
                _context.Tblservices.Remove(item);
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
                var item = _context.Tblservices.First(tg => tg.Serviceid == id);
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