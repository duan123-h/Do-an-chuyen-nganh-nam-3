using hospital.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace hospital.Areas.His.ViewComponents
{
    public class HisheaderViewComponent : ViewComponent
    {
        private readonly HospitalContext _context;
        public HisheaderViewComponent(HospitalContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try{
                int? Doctorid;
                var cookieResult = await HttpContext.AuthenticateAsync("HisCookieAuthentication");
                if(cookieResult!=null){
                     Doctorid= int.Parse(cookieResult!.Principal!.FindFirst("Doctorid")!.Value);
                }else{
                    Doctorid=null;
                }
                return await Task.FromResult<IViewComponentResult>(View(_context.Tbldoctors.FirstOrDefault(a=>a.Doctorid==Doctorid)));
            }catch(Exception ex){
                return Content("<div class='alert alert-danger'>"+ex.ToString()+"</div>");
            }
        }
    }
}
