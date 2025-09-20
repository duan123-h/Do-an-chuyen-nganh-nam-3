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
    public class PatienttreatmentController : Controller
    {
        private readonly ILogger<PatienttreatmentController> _logger;
        private readonly HospitalContext _context;
        public PatienttreatmentController(ILogger<PatienttreatmentController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult index(int id,string Redirecurl)
        {
            var query=_context.Tblmedicalexaminations.Include(m=>m.Outpatientregistration.Patient).Include(m=>m.Outpatientregistration.Outpatientclinic).FirstOrDefault(m=>m.Medicalexaminationid==id);
            if(query==null){
                return NotFound();
            }
            ViewBag.diseases=_context.Tbldiseases.ToList();
            ViewBag.Redirecurl=Redirecurl;
            ViewBag.patienttreatmenttypes=_context.Tblpatienttreatmenttypes.ToList();
            return View(query);
        }
        public IActionResult Dischargeprescription(int id,string Redirecurl,int Treatmenttypeid)
        {
            var query=_context.Tblmedicalexaminations.Include(m=>m.Outpatientregistration.Patient).Include(m=>m.Outpatientregistration.Outpatientclinic).FirstOrDefault(m=>m.Medicalexaminationid==id);
            if(query==null){
                return NotFound();
            }
            ViewBag.Treatmenttypeid=Treatmenttypeid;
            ViewBag.diseases=_context.Tbldiseases.ToList();
            ViewBag.medicines=_context.Tblmedicines.ToList();
            ViewBag.prescriptions=_context.Tblprescriptions.Include(p=>p.Tblprescriptiondetails).ThenInclude(p=>p.Medicine).FirstOrDefault(p=>p.Medicalexaminationid==id);
            ViewBag.Redirecurl=Redirecurl;
            return View(query);
        }
        [HttpPost]
        public IActionResult Dischargeprescription(Tblprescription p,List<Tblprescriptiondetail> pds,int Treatmenttypeid,string Redirecurl)
        {
            var item1=_context.Tblprescriptions.FirstOrDefault(pp=>pp.Medicalexaminationid==p.Medicalexaminationid);
            var Doctorid= int.Parse(HttpContext.User.FindFirst("Doctorid")!.Value);
            var item2=_context.Tblmedicalexaminations.FirstOrDefault(pp=>pp.Medicalexaminationid==p.Medicalexaminationid);
            if(item1==null){
                if(pds.Count()>0&&item2!=null){
                    p.Doctorid=Doctorid;
                    _context.Tblprescriptions.Add(p);
                    _context.SaveChanges();
                    foreach(var i in pds){
                        i.Prescriptionid=p.Prescriptionid;
                        _context.Tblprescriptiondetails.Add(i);
                    };
                    var item3=_context.Tbloutpatientregistrations.First(x=>x.Outpatientregistrationid==item2.Outpatientregistrationid);
                    item3.Examinationstatusid=3;
                    _context.Tbloutpatientregistrations.Update(item3);
                    item2.Treatmenttypeid=Treatmenttypeid;
                    _context.Tblmedicalexaminations.Update(item2);
                    _context.SaveChanges();
                }
            }else{
                if(pds.Count()>0){
                    item1.Doctorid=Doctorid;
                    item1.Doctoradvice=p.Doctoradvice;
                    item1.Prescriptiondate=p.Prescriptiondate;
                    _context.Tblprescriptions.Update(item1);
                    var query=_context.Tblprescriptiondetails.Where(p=>p.Prescriptionid==item1.Prescriptionid).ToList();
                    _context.Tblprescriptiondetails.RemoveRange(query);
                    foreach(var i in pds){
                        i.Prescriptionid=item1.Prescriptionid;
                        _context.Tblprescriptiondetails.Add(i);
                    };
                    _context.SaveChanges();
                }
            }
            return Redirect(Redirecurl);
            // var query=_context.Tblmedicalexaminations.Include(m=>m.Outpatientregistration.Patient).Include(m=>m.Outpatientregistration.Outpatientclinic).FirstOrDefault(m=>m.Medicalexaminationid==id);
            // if(query==null){
            //     return NotFound();
            // }
            // ViewBag.Treatmenttypeid=Treatmenttypeid;
            // ViewBag.diseases=_context.Tbldiseases.ToList();
            // ViewBag.medicines=_context.Tblmedicines.ToList();
            // ViewBag.Redirecurl=Redirecurl;
            // return View(query);
        }
        
    }
}