using hospital.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace hospital.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly HospitalContext _context;
        public SliderViewComponent(HospitalContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try{
                var query=_context.Tblsliders.Where(s=>s.Isactive==true).OrderBy(s=>s.Displayorder).ToList();
                return await Task.FromResult<IViewComponentResult>(View(query));
            }catch(Exception ex){
                return Content("<div class='alert alert-danger'>"+ex.ToString()+"</div>");
            }
        }
    }
}
