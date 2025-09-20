
// dotnet ef dbcontext scaffold "Server=LAPTOP-25DCSL9C\SQLEXPRESS;Database=Hospital;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --force
using Microsoft.EntityFrameworkCore;
using hospital.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<HospitalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication().AddCookie("AdminCookieAuthentication",options=>{
    options.LoginPath="/Admin/user/login";
}).AddCookie("HisCookieAuthentication",options=>{
    options.LoginPath="/His/Doctor/login";
});
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true; 
});
var app = builder.Build();
app.UseSession();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app. MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app. MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
app.UseStatusCodePages(async context=>
{
    var response = context.HttpContext.Response;
    if (response.StatusCode == 404)
    {
        if (context.HttpContext.Request.Path.StartsWithSegments("/Admin"))
        {
            context.HttpContext.Response.Redirect("/Admin/Error/Error404");
        }
        else
        {
            context.HttpContext.Response.Redirect("/Error/Error404");
        }
    }
});

app.Run();
