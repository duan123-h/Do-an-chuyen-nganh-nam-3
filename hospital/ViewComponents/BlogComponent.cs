using hospital.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace hospital.ViewComponents
{
    public class BlogViewComponent : ViewComponent
    {
        private readonly HospitalContext _context;
        public BlogViewComponent(HospitalContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try{
                var query=_context.Tblblogs.Where(s=>s.Isactive==true).Take(5).ToList();
                return await Task.FromResult<IViewComponentResult>(View(query));
            }catch(Exception ex){
                return Content("<div class='alert alert-danger'>"+ex.ToString()+"</div>");
            }
        }
    }
}
