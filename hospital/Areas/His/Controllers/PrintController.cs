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
     [Authorize(AuthenticationSchemes ="HisCookieAuthentication")]
    public class PrintController : Controller
    {
        private readonly ILogger<PrintController> _logger;
        private readonly HospitalContext _context;
        public PrintController(ILogger<PrintController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Prescription(int? id)
        {
            var item=_context.Tblprescriptions.Include(o=>o.Doctor).Include(o=>o.Medicalexamination.Outpatientregistration.Patient).Include(o=>o.Tblprescriptiondetails).ThenInclude(o=>o.Medicine).FirstOrDefault(d=>d.Medicalexaminationid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        public IActionResult Outpatientregistration(int? id)
        {
            var item=_context.Tbloutpatientregistrations.Include(o=>o.Department).Include(o=>o.Patient).Include(o=>o.Outpatientclinic).FirstOrDefault(d=>d.Outpatientregistrationid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        public IActionResult hdcls(int? id)
        {
            var item=_context.Tblservicerequests.Include(o=>o.Doctor).Include(o=>o.Medicalexamination).Include(o=>o.Tblservicerequestdetails).ThenInclude(o=>o.Outpatientclinic).Include(o=>o.Tblservicerequestdetails).ThenInclude(o=>o.Service).Include(o=>o.Patient).FirstOrDefault(d=>d.Servicerequestid==id);
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
    }
}