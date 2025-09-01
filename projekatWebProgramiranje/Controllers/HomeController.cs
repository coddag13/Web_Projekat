using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class HomeController : Controller
    {
        
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Auth");
        }

        
        public ActionResult Welcome()
        {
            ViewBag.User = Session["USER"];
            ViewBag.Role = Session["ULOGA"];

            if (ViewBag.User == null)
            {
                return RedirectToAction("Index", "Auth");
            }

            return View();
        }
    }
}