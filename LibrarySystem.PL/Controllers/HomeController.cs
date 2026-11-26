using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.PL.Models;

namespace LibrarySystem.PL.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // UseExceptionHandler sends any unhandled exception here
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ServerError()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View("InternalServerError");
        }

        // UseStatusCodePagesWithReExecute sends here => /Home/StatusCode?code=404
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public new IActionResult StatusCode(int code)
        {
            if (code >= StatusCodes.Status500InternalServerError)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return View("InternalServerError");
            }

            Response.StatusCode = code;
            return View("NotFound");
        }
    }
}
