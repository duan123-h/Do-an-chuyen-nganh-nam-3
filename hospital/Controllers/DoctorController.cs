using hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace hospital.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ILogger<DoctorController> _logger;
        private readonly HospitalContext _context;

        public DoctorController(ILogger<DoctorController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(int? department)
        {
            ViewBag.departments=_context.Tbldepartments.ToList();
            if(department==null){
                var query=_context.Tbldoctors.ToList();
                return View(query);
            }else{
                var query=_context.Tbldoctors.Where(d=>d.Departmentid==department).ToList();
                return View(query);
            }
        }
        [Route("Doctor/{alias}-{id}")]
        public IActionResult Detail(int? id)
        {
            if(id==null){
                return NotFound();
            };
            var query=_context.Tbldoctors.Include(d=>d.Department).FirstOrDefault(d=>d.Doctorid==id);
            if(query==null){
                return NotFound();
            }
            ViewBag.relationdoctors=_context.Tbldoctors.Where(d=>d.Departmentid==query.Departmentid&&d.Doctorid!=id).ToList();
            return View(query);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
