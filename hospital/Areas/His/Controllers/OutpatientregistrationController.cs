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
    public class OutpatientregistrationController : Controller
    {
        private readonly ILogger<OutpatientregistrationController> _logger;
        private readonly HospitalContext _context;
        public OutpatientregistrationController(ILogger<OutpatientregistrationController> logger, HospitalContext context)
        {
            _context=context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var Departmentid= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
            var query = _context.Tbloutpatientregistrations.Include(o=>o.Outpatientclinic).Include(o=>o.Department).Include(o=>o.Patient).Where(o=>o.Departmentid==Departmentid).ToList();
            return View(query);
        }
        public IActionResult Indexdoctor()
        {
            var id = HttpContext.Session.GetInt32("patientclinicid");
            if(id==null){
                return RedirectToAction("Setuppatientclinic","Setting",new{area ="His"});
            }
            var query = _context.Tbloutpatientregistrations.Include(o=>o.Outpatientclinic).Include(o=>o.Examinationstatus).Include(o=>o.Department).Include(o=>o.Patient).Where(o=>o.Outpatientclinicid==id).OrderByDescending(o=>o.Registrationtime.Value.Date).ThenBy(o=>o.Queueorder).ToList();
            return View(query);
        }
        public IActionResult Create()
        {
            var Departmentid= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
            var query=_context.Tbloutpatientclinics.Where(o=>o.Departmentid==Departmentid).ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tblpatient p,Tbloutpatientregistration opr)
        {
            try{
                var Patientid=p.Personalid;
                var Departmentid= int.Parse(HttpContext.User.FindFirst("Departmentid")!.Value);
                var patient =_context.Tblpatients.FirstOrDefault(o=>o.Personalid==Patientid);
                if(patient==null){
                    _context.Tblpatients.Add(p);
                    _context.SaveChanges();
                    int stt = _context.Tbloutpatientregistrations.Where(o=>o.Departmentid==Departmentid&&o.Registrationtime.Value.Date==DateTime.Now.Date).Select(o => (int?)o.Queueorder).ToList().DefaultIfEmpty(0).Max() ?? 0;
                    opr.Patientid=p.Patientid;
                    opr.Queueorder=stt+1;
                    opr.Examinationstatusid=1;
                    opr.Departmentid=Departmentid;
                    _context.Tbloutpatientregistrations.Add(opr);
                    _context.SaveChanges();
                    return Ok(new { Status = 200, id = opr.Outpatientregistrationid });
                }else{
                    var patientexaminationstatus =_context.Tbloutpatientregistrations.FirstOrDefault(o=>o.Patientid==patient.Patientid&&o.Outpatientclinicid==opr.Outpatientclinicid&&(o.Examinationstatusid==1||o.Examinationstatusid==2));
                    if(patientexaminationstatus!=null){
                        return Ok(new { Status = 400, Message = "Bệnh nhân này đang chờ khám hoặc đang khám!" });
                    }
                    patient.Fullname=p.Fullname;
                    patient.Gender=p.Gender;
                    patient.Address=p.Address;
                    patient.Dateofbirth=p.Dateofbirth;
                    patient.Provinceid=p.Provinceid;
                    patient.Districtid=p.Districtid;
                    patient.Communeid=p.Communeid;
                    patient.Hamletid=p.Hamletid;
                    patient.Ethnicid=p.Ethnicid;
                    patient.Phone=p.Phone;
                    patient.Email=p.Email;
                    _context.Tblpatients.Update(patient);
                    int stt = _context.Tbloutpatientregistrations.Where(o=>o.Departmentid==Departmentid&&o.Registrationtime.Value.Date==DateTime.Now.Date).Select(o => (int?)o.Queueorder).ToList().DefaultIfEmpty(0).Max() ?? 0;
                    opr.Patientid=patient.Patientid;
                    opr.Queueorder=stt+1;
                    opr.Examinationstatusid=1;
                    opr.Departmentid=Departmentid;
                    _context.Tbloutpatientregistrations.Add(opr);
                    _context.SaveChanges();
                    return Ok(new { Status = 200, id = opr.Outpatientregistrationid });
                }
            }catch{
                return Ok(new { Status = 500, Message = "Lỗi chưa xác định!" });
            }
            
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
        [Route("Api/Outpatientregistration/Getinformation/{id}")]
        public IActionResult Getinformation(int ?id)
        {
            if(id==null){
                return NotFound();
            }
            var query = _context.Tbloutpatientregistrations.Include(o=>o.Patient).Include(o=>o.Outpatientclinic).Include(o=>o.Tblmedicalexaminations).ThenInclude(o=>o.Treatmenttype).FirstOrDefault(p=>p.Outpatientregistrationid==id);
            if(query==null){
                return NotFound();
            }
            return Ok(query);
        }
    }
}