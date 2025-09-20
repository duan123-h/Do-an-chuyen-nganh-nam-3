// using System;
// using System.Collections.Generic;
// using System.Diagnostics;
// using System.Linq;
// using System.Threading.Tasks;
// using DO_AN_WEB_THUE_SACH.Areas.Admin.Models;
// using DO_AN_WEB_THUE_SACH.Database;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;

// namespace DO_AN_WEB_THUE_SACH.Areas.Admin.Controllers
// {
//     [Area("Admin")]
//     [Authorize(AuthenticationSchemes ="AdminCookieAuthentication")]
//     public class HomeController : Controller
//     {
//         private readonly ILogger<HomeController> _logger;
//         private readonly RentalModel rentalModel ;
//         private readonly UserModel UserModel ;

//         public HomeController(ILogger<HomeController> logger,BookContext context)
//         {
//             _logger = logger;
//             rentalModel=new RentalModel(context);
//             UserModel=new UserModel(context);

//         }

//         public IActionResult Index()
//         {
//             ViewBag.user=UserModel.GetReader();
//             return View(rentalModel.GetAll());
//         }

//         [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//         public IActionResult Error()
//         {
//             return View("Error!");
//         }
//     }
// }