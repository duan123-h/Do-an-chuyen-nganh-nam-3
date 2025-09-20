// using System;
// using System.Collections.Generic;
// using System.Diagnostics;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Logging;

// namespace DO_AN_WEB_THUE_SACH.Areas.Admin.Controllers
// {
//     [Area("Admin")]
//     public class ErrorController : Controller
//     {
//         private readonly ILogger<ErrorController> _logger;

//         public ErrorController(ILogger<ErrorController> logger)
//         {
//             _logger = logger;
//         }
//         [HttpGet]
//         public IActionResult Error404()
//         {
//             return View();
//         }
//     }
// }