using hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Authorization;

namespace hospital.Areas.Admin.Controllers
{
    [Area("Admin")]
     [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
    public class MenuController : Controller
    {
		private readonly HospitalContext _context;
        private readonly ILogger<MenuController> _logger;
        public MenuController(ILogger<MenuController> logger, HospitalContext context)
        {
            _context = context;
            _logger = logger;
        }
        public IActionResult Index()
        {
            var query = _context.Tblmenus.ToList();
            return View(query);
        }
        public IActionResult Delete(int id)
        {
            try
            {
                 var item = _context.Tblmenus.First(m=>m.Menuid==id);
                 _context.Tblmenus.Remove(item);
                 _context.SaveChanges();
				return Redirect("/Admin/Menu");
			}
			catch 
            {
				return Redirect("/Admin/Menu");
			}
        }
        public IActionResult Create()
        {
             var query = _context.Tblmenus.ToList();
            return View(query);
        }
        [HttpPost]
        public IActionResult Create(Tblmenu mn)
        {
            try
            {
                _context.Tblmenus.Add(mn);
                _context.SaveChanges();
                return Redirect("/Admin/Menu");
            }
            catch 
            {
                return Redirect("/Admin/Menu");
            }
        }
        public IActionResult Edit(int id)
        {
            ViewBag.menus=_context.Tblmenus.ToList();
            var item=_context.Tblmenus.First(m=>m.Menuid==id);
            return View(item);
        }
        [HttpPost]
        public IActionResult Edit(Tblmenu mn)
        {
            try
            {
               _context.Tblmenus.Update(mn);
               _context.SaveChanges();
                return Redirect("/Admin/Menu");
            }
            catch 
            {
                return Redirect("/Admin/Menu");
            }
        }
        public IActionResult Isactive(int id)
        {
            try
            {
                var item =_context.Tblmenus.First(m=>m.Menuid==id);
                item.Isactive=!item.Isactive;
                _context.SaveChanges();
                return Redirect("/Admin/Menu");
            }
            catch 
            {
                return Redirect("/Admin/Menu");
            }
        }
    }
}
