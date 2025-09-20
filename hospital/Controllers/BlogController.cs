using hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace hospital.Controllers
{
    public class BlogController : Controller
    {
        private readonly ILogger<BlogController> _logger;
        private readonly HospitalContext _context;

        public BlogController(ILogger<BlogController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index(string? search)
        {
            if(search==null){
                var query=_context.Tblblogs.Where(d=>d.Isactive==true).ToList();
                return View(query);
            }else{
                var query=_context.Tblblogs.Where(d=>(d.Blogid.ToString()==search||d.Title.Contains(search))&&d.Isactive==true).ToList();
                return View(query);
            }
        }
        [Route("Blog/{alias}-{id}")]
        public IActionResult Detail(int? id)
        {
            if(id==null){
                return NotFound();
            };
            var query=_context.Tblblogs.FirstOrDefault(d=>d.Blogid==id);
            if(query==null){
                return NotFound();
            }
            return View(query);
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
