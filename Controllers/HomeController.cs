using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BlogDemo.Controllers
{

    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                else if (User.IsInRole("Author"))
                {
                    return RedirectToAction("Index", "Author");
                }
                else if (User.IsInRole("Reader"))
                {
                    return RedirectToAction("Index", "Reader");
                }
                else
                {
                    return RedirectToAction("Index", "Home"); // Fallback or default action
                }
            }
            else
            {
                return RedirectToAction("Login", "Account"); // Assuming you have an AccountController with a Login action
            }
        }
    }

    //new one this the one

    //    public class HomeController : Controller
    //    {
    //        public ActionResult Index()
    //        {
    //            return View();
    //        }

    //        public ActionResult About()
    //        {
    //            ViewBag.Message = "Your application description page.";

    //            return View();
    //        }

    //        public ActionResult Contact()
    //        {
    //            ViewBag.Message = "Your contact page.";

    //            return View();
    //        }
    //    }
}



