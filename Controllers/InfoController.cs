using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

namespace BlogDemo.Controllers
{
    public class InfoController : Controller
    {
        public ActionResult About()
        {
            return View();
        }

        public ActionResult FAQ()
        {
            return View();
        }

        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult Career()
        {
            return View();
        }

        // Action method for the Contact Us page (GET)
        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        // Action method to handle form submission (POST)
        [HttpPost]
        public ActionResult ContactUs(string name, string email, string message)
        {
            // Handle form submission logic (save data, send email, etc.)
            // For now, just return the Contact Us view with a success message

            TempData["SuccessMessage"] = "Our admin will reach you soon!";
            return RedirectToAction("ContactUs");
        }
    }
}
