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
    public class MedicalexaminationController : Controller
    {
        private readonly ILogger<MedicalexaminationController> _logger;
        private readonly HospitalContext _context;
        public MedicalexaminationController(ILogger<MedicalexaminationController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Examine(int id)
        {
            var item2=_context.Tbloutpatientregistrations.Include(o=>o.Patient).FirstOrDefault(m=>m.Outpatientregistrationid==id);
            if(item2==null){
                return NotFound();
            }else{
                var query=_context.Tblmedicalexaminations.Include(m=>m.Outpatientregistration!.Patient).Include(m=>m.Outpatientregistration!.Outpatientclinic).FirstOrDefault(m=>m.Outpatientregistrationid==id);
                ViewBag.diseases=_context.Tbldiseases.ToList();
                var Departmentid= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
                ViewBag.history=_context.Tblmedicalexaminations.Include(m=>m.Outpatientregistration!.Outpatientclinic).Include(m=>m.Outpatientregistration).Include(m=>m.Treatmenttype).Include(m=>m.Doctor).Where(m=>m.Outpatientregistration!.Departmentid==Departmentid&&m.Outpatientregistration.Examinationstatusid==3).ToList();
                if (query == null)
                {
                    item2.Examinationstatusid = 2;
                    _context.Tbloutpatientregistrations.Update(item2);
                    _context.SaveChanges();
                    Tblmedicalexamination item = new Tblmedicalexamination();
                    item.Outpatientregistrationid = item2.Outpatientregistrationid;
                    item.Outpatientregistration = item2;
                    return View(item);
                }
                return View(query);
            }
        }
        [HttpPost]
        public IActionResult Examine(Tblmedicalexamination me,string Redirecurl)
        {
            var Doctorid= int.Parse(HttpContext.User.FindFirst("Doctorid")!.Value);
            var item=_context.Tblmedicalexaminations.FirstOrDefault(m=>m.Medicalexaminationid==me.Medicalexaminationid);
            var item2=_context.Tbloutpatientregistrations.FirstOrDefault(m=>m.Outpatientregistrationid==me.Outpatientregistrationid);
            try{
                if(item2!=null){
                    if(item==null){
                        me.Doctorid=Doctorid;
                        _context.Tblmedicalexaminations.Add(me);
                        _context.SaveChanges();
                        TempData["SuccessMessage"] = "Lưu thông tin khám bệnh thành công!";
                        TempData["Success"] = true;
                    }else{
                        item.Doctorid=Doctorid;
                        item.Heartrate=me.Heartrate;
                        item.Generalexam=me.Generalexam;
                        item.Bodypartexam=me.Bodypartexam;
                        item.Temperature=me.Temperature;
                        item.Bloodpressure=me.Bloodpressure;
                        item.Weight=me.Weight;
                        item.Height=me.Height;
                        item.Diagnosis=me.Diagnosis;
                        item.Diseaseid=me.Diseaseid;
                        item.Diseasename=me.Diseasename;
                        _context.Tblmedicalexaminations.Update(item);
                        _context.SaveChanges();
                        TempData["SuccessMessage"] = "Lưu thông tin khám bệnh thành công!";
                        TempData["Success"] = true;
                    }
                }else{
                    return NotFound();
                }
            }catch{
                TempData["SuccessMessage"] = "Lưu thông tin khám bệnh thất bại!";
                TempData["Success"] = false;
            }
            if(!string.IsNullOrEmpty(Redirecurl)){
                return Redirect(Redirecurl);
            }
            return RedirectToAction("index",new {area="His"});
        }
        public IActionResult Edit(int? id)
        {
            var item=_context.Tbloutpatientregistrations.Include(o=>o.Patient).FirstOrDefault(d=>d.Outpatientregistrationid==id);
            var Departmentid= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
            ViewBag.outpatientclinics1=_context.Tbloutpatientclinics.Where(o=>o.Departmentid==Departmentid).ToList();
            if(id==null){
                return NotFound();
            }
            if(item==null){
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tbloutpatientregistration o,Tblpatient p)
        {
            var outpatientregistration =_context.Tbloutpatientregistrations.First(oo=>oo.Outpatientregistrationid==o.Outpatientregistrationid);
            var patient =_context.Tblpatients.First(oo=>oo.Patientid==outpatientregistration.Patientid);
                patient.Fullname=p.Fullname;
                patient.Personalid=p.Personalid;
                patient.Gender=p.Gender;
                patient.Dateofbirth=p.Dateofbirth;
                patient.Address=p.Address;
                patient.Provinceid=p.Provinceid;
                patient.Districtid=p.Districtid;
                patient.Communeid=p.Communeid;
                patient.Hamletid=p.Hamletid;
                patient.Ethnicid=p.Ethnicid;
                patient.Phone=p.Phone;
                patient.Email=p.Email;
                outpatientregistration.Outpatientclinicid=o.Outpatientclinicid;
                _context.Tblpatients.Update(patient);
                _context.Tbloutpatientregistrations.Update(outpatientregistration);
                _context.SaveChanges();
                return RedirectToAction("index",new {area="His"});
            // try
            // {
            //     var patient =_context.Tblpatients.First(oo=>oo.Patientid==o.Patientid);
            //     var outpatientregistration =_context.Tbloutpatientregistrations.First(oo=>oo.Outpatientregistrationid==o.Outpatientregistrationid);
            //     patient.Fullname=p.Fullname;
            //     patient.Personalid=p.Personalid;
            //     patient.Gender=p.Gender;
            //     patient.Address=p.Address;
            //     patient.Provinceid=p.Provinceid;
            //     patient.Districtid=p.Districtid;
            //     patient.Communeid=p.Communeid;
            //     patient.Hamletid=p.Hamletid;
            //     patient.Ethnicid=p.Ethnicid;
            //     patient.Phone=p.Phone;
            //     patient.Email=p.Email;
            //     outpatientregistration.Outpatientclinicid=o.Outpatientclinicid;
            //     _context.Tblpatients.Update(patient);
            //     _context.Tbloutpatientregistrations.Update(outpatientregistration);
            //     _context.SaveChanges();
            //     return RedirectToAction("index",new {area="His"});
            // }
            // catch 
            // {
            //     return RedirectToAction("index",new { area = "His" });
            // }
        }
        // public IActionResult Isactive(int id)
        // {
        //     try
        //     {
        //         var item = _context.Tbloutpatientclinics.First(tg => tg.Outpatientclinicid == id);
        //         item.Isactive=!item.Isactive;
        //         _context.SaveChanges();
		// 		 return RedirectToAction("index",new { area = "His" });
        //     }
        //     catch 
        //     {
        //          return RedirectToAction("index",new { area = "His" });
        //     }
        // }
        public IActionResult Delete(int id)
        {
            try
            {
                var item=_context.Tbloutpatientregistrations.First(s=>s.Outpatientregistrationid==id);
                _context.Tbloutpatientregistrations.Remove(item);
                _context.SaveChanges();
				return RedirectToAction("index",new { area = "His" });
			}
			catch 
            {
				return RedirectToAction("index",new { area = "His" });
			}
        }
    }
}