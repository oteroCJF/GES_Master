using DGSG.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DGSG.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration configuration;

        public HomeController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "policyAdministrador")]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]        
        public IActionResult Error()
        {
            var exception = HttpContext.Features.Get<IExceptionHandlerFeature>();

            ViewData["statusCode"] = HttpContext.Response.StatusCode;
            ViewData["message"] = exception.Error.Message;
            ViewData["stackTrace"] = exception.Error.StackTrace;

            return View();
            //return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [AllowAnonymous]
        [Route("Home/Login/{id}")]
        public IActionResult Login(int id)
        {
            UserCookie user = new UserCookie();
            user.Id = id;
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> LoginForm(UserCookie keys)
        {
            if (LoginUser(keys.Usuario, keys.Password))
            {
                //var claims = new List<Claim>
                //{
                //    new Claim(ClaimTypes.UserData, "vip")
                //};
                //var userIdentity = new ClaimsIdentity(claims, "vip");
                //ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);
                //HttpContext.User.AddIdentity(userIdentity);
                //await HttpContext.SignInAsync(principal);
                //await HttpContext.Authentication.SignInAsync("Windows", principal);

                HttpContext.Session.Clear();
                HttpContext.Session.SetString("netSession", "vip");

                return RedirectToAction("Detalle", "Resguardo", new { id = keys.Id });
            }
            return RedirectToAction("Login", "Home", new { id = keys.Id });
        }

        private bool LoginUser(string username, string password)
        {
            string user = configuration.GetSection("validacion:usuario").Value;
            string pass = configuration.GetSection("validacion:pass").Value;

            return (username == user && password == pass) ? true : false;
        }

        [AllowAnonymous]
        public IActionResult Logout()
        {
            return View();
        }


    }
}