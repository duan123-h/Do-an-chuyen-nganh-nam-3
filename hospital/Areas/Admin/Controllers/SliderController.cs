using hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Authorization;

namespace hospital.Areas.Admin.Controllers
{
    [Area("Admin")]
     [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
    public class SliderController : Controller
    {
        private readonly HospitalContext _context;
        private readonly ILogger<SliderController> _logger;
        public SliderController(ILogger<SliderController> logger, HospitalContext context)
        {
			_context=context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tblsliders.OrderBy(s => s.Displayorder).ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                var item = _context.Tblsliders.First(tg => tg.Sliderid == id);
                _context.Tblsliders.Remove(item);
                _context.SaveChanges();
				return Redirect("/Admin/Slider");
			}
			catch 
            {
				return Redirect("/Admin/Slider");
			}
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Tblslider s)
        {
            try
            {
                _context.Tblsliders.Add(s);
                _context.SaveChanges();
                return Redirect("/Admin/Slider");
            }
            catch 
            {
                return Redirect("/Admin/Slider");
            }
        }
        public IActionResult Edit(int id)
        {
            var item = _context.Tblsliders.FirstOrDefault(s=>s.Sliderid==id);
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblslider s)
        {
            try
            {
                _context.Tblsliders.Update(s);
                _context.SaveChanges();
                return Redirect("/Admin/Slider");
            }
            catch 
            {
                return Redirect("/Admin/Slider");
            }
        }

        public IActionResult Isactive(int id)
        {
            try
            {
                var item = _context.Tblsliders.First(tg => tg.Sliderid == id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
				return Redirect("/Admin/Slider");
            }
            catch 
            {
                return Redirect("/Admin/Slider");
            }
        }
    }
}
