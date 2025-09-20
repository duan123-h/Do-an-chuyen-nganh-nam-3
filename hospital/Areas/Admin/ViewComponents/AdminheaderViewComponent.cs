using hospital.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

namespace hospital.Areas.Admin.ViewComponents
{
    public class AdminheaderViewComponent : ViewComponent
    {
        private readonly HospitalContext _context;
        public AdminheaderViewComponent(HospitalContext context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            try{
                int? userid;
                var cookieResult = await HttpContext.AuthenticateAsync("AdminCookieAuthentication");
                if(cookieResult!=null){
                     userid= int.Parse(cookieResult!.Principal!.FindFirst("userid")!.Value);
                }else{
                    userid=null;
                }
                return await Task.FromResult<IViewComponentResult>(View(_context.Tblusers.FirstOrDefault(a=>a.Userid==userid)));
            }catch(Exception ex){
                return Content("<div class='alert alert-danger'>"+ex.ToString()+"</div>");
            }
        }
    }
}
