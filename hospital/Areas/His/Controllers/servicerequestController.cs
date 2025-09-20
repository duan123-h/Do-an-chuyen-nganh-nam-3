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

namespace hospital.Areas.His.Controllers
{
    [Area("His")]
    [Authorize(AuthenticationSchemes = "HisCookieAuthentication")]
    public class servicerequestController : Controller
    {
        private readonly ILogger<servicerequestController> _logger;
        private readonly HospitalContext _context;
        public servicerequestController(ILogger<servicerequestController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult index(int id)
        {
            var item = _context.Tblmedicalexaminations.Include(x => x.Outpatientregistration).FirstOrDefault(x => x.Medicalexaminationid == id);
            if (item == null)
            {
                return NotFound();
            }
            ViewBag.Medicalexamination = item;
            ViewBag.patient = _context.Tblpatients.FirstOrDefault(m => m.Patientid == item.Outpatientregistration.Patientid);
            var query = _context.Tblservicerequests.Include(s => s.Doctor).Where(m => m.Medicalexaminationid == id).ToList();
            return View(query);
        }
        public IActionResult indexdoctor()
        {
            var id = HttpContext.Session.GetInt32("patientclinicid");
            if (id == null)
            {
                return RedirectToAction("Setuppatientclinic", "Setting", new { area = "His" });
            }
            var query = _context.Tblservicerequestdetails.Include(s => s.Service).Include(s => s.Outpatientclinic).Include(s => s.Service).Include(s => s.Servicerequest.Doctor).Include(s => s.Servicerequest.Patient).Where(m => m.Outpatientclinicid == id).ToList();
            return View(query);
        }
        public IActionResult result(int id)
        {
            var item = _context.Tblservicerequestdetails.Include(x => x.Outpatientclinic).Include(x => x.Servicerequest).FirstOrDefault(x => x.Servicerequestdetailid == id);
            if (item == null)
            {
                return NotFound();
            }
            var item2 = _context.Tblmedicalexaminations.Include(x => x.Outpatientregistration).First(x => x.Medicalexaminationid == item.Servicerequest.Medicalexaminationid);
            ViewBag.Medicalexamination = item2;
            ViewBag.patient = _context.Tblpatients.FirstOrDefault(m => m.Patientid == item2!.Outpatientregistration!.Patientid);
            return View(item);
        }
        public IActionResult resultdoctor(int id)
        {
            var item = _context.Tblservicerequestdetails.Include(x => x.Servicerequest.Medicalexamination).Include(x => x.Servicerequest.Doctor).Include(x => x.Servicerequest.Patient).Include(x => x.Service).FirstOrDefault(x => x.Servicerequestdetailid == id);
            if (item == null)
            {
                return NotFound();
            }
            if (item.Status == 1)
            {
                item.Status = 2;
                item.Starttime = DateTime.Now;
                _context.Tblservicerequestdetails.Update(item);
                _context.SaveChanges();
            }
            var item2 = _context.Tblmedicalexaminations.Include(x => x.Outpatientregistration).First(x => x.Medicalexaminationid == item.Servicerequest.Medicalexaminationid);
            ViewBag.Medicalexamination = item2;
            ViewBag.patient = _context.Tblpatients.FirstOrDefault(m => m.Patientid == item2!.Outpatientregistration!.Patientid);
            return View(item);
        }
        [HttpPost]
        public IActionResult resultdoctor(Tblservicerequestdetail srd)
        {
            var item = _context.Tblservicerequestdetails.Include(x => x.Servicerequest.Medicalexamination).Include(x => x.Servicerequest.Doctor).Include(x => x.Servicerequest.Patient).FirstOrDefault(x => x.Servicerequestdetailid == srd.Servicerequestdetailid);
            if (item == null)
            {
                return NotFound();
            }
            item.Result = srd.Result;
            item.Resultimage = srd.Resultimage;
            if (item.Status == 2)
            {
                item.Status = 3;
                item.Endtime = DateTime.Now;
            }
            _context.Tblservicerequestdetails.Update(item);
            _context.SaveChanges();
            return RedirectToAction("indexdoctor", new { area = "his", id = item.Servicerequestid });
        }
        public IActionResult create(int id)
        {
            var item2 = _context.Tblmedicalexaminations.Include(x => x.Outpatientregistration).FirstOrDefault(x => x.Medicalexaminationid == id);
            if (item2 == null)
            {
                return NotFound();
            }
            try
            {
                var item = new Tblservicerequest
                {
                    Medicalexaminationid = id,
                    Patientid = item2!.Outpatientregistration!.Patientid,
                    Doctorid = int.Parse(HttpContext.User.FindFirst("Doctorid")!.Value)
                };
                _context.Tblservicerequests.Add(item);
                _context.SaveChanges();
                return RedirectToAction("detail", new { area = "his", id = item.Servicerequestid });
            }
            catch
            {
                return RedirectToAction("index", new { area = "admin" });
            }
        }
        [HttpPost]
        public IActionResult detailcreate(Tblservicerequestdetail srd)
        {
            var item = _context.Tblservicerequests.FirstOrDefault(x => x.Servicerequestid == srd.Servicerequestid);
            if (item == null)
            {
                return NotFound();
            }
            try
            {

                var requestDate = item!.Requesttime!.Value.Date;
                int currentCount = _context.Tblservicerequestdetails.Where(d => d.Servicerequest.Servicerequestid == item.Servicerequestid && d.Servicerequest!.Requesttime!.Value.Date == requestDate).Count();
                srd.Queueorder = currentCount + 1;
                _context.Tblservicerequestdetails.Add(srd);
                _context.SaveChanges();
                return RedirectToAction("detail", new { area = "his", id = item.Servicerequestid });
            }
            catch
            {
                return RedirectToAction("index", new { area = "admin" });
            }
        }
        public IActionResult detail(int id)
        {
            ViewBag.Servicetypes = _context.Tblservicecategories.Include(st => st.Tblservices.Where(sc=>sc.Isactive==true)).ThenInclude(s => s.Tblservicelocations).ThenInclude(sc => sc.Outpatientclinic).Where(sc=>sc.Isactive==true).ToList();
            var query = _context.Tblservicerequests.Include(s => s.Tblservicerequestdetails).ThenInclude(x => x.Outpatientclinic).Include(s => s.Tblservicerequestdetails).ThenInclude(s => s.Service).FirstOrDefault(s => s.Servicerequestid == id);
            return View(query);
        }
        public IActionResult Deletedetail(int id)
        {
            var item = _context.Tblservicerequestdetails.First(s => s.Servicerequestdetailid == id);
            if (item == null)
            {
                return NotFound();
            }
            if (item.Status > 1)
            {
                return RedirectToAction("detail", new { area = "his", id = item.Servicerequestid });
            }
            try
            {
                _context.Tblservicerequestdetails.Remove(item);
                _context.SaveChanges();
                return RedirectToAction("detail", new { area = "his", id = item.Servicerequestid });
            }
            catch
            {
                return RedirectToAction("detail", new { area = "his", id = item.Servicerequestid });
            }
        }
        public IActionResult Delete(int id)
        {
            var item = _context.Tblservicerequests.First(s=>s.Servicerequestid==id);
            if (item==null) {
                return NotFound();
            }
            try
            {
                _context.Tblservicerequests.Remove(item);
                _context.SaveChanges();
                return RedirectToAction("index", new { area = "his", id = item.Medicalexaminationid });
            }
            catch
            {
                return RedirectToAction("index", new { area = "his", id = item.Medicalexaminationid });
            }
        }
        
    }
}