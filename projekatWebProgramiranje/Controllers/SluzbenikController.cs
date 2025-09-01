using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class SluzbenikController : Controller
    {
        private bool NotLogged() => Session["USER"] == null;
        private bool IsSluzbenik() => (string)Session["ULOGA"] == "Sluzbenik";

        // GET: /Sluzbenik
        public ActionResult Index()
        {
            if (NotLogged()) return RedirectToAction("Index", "Auth");
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");

            ViewBag.Message = TempData["msg"];
            ViewBag.Username = (string)Session["USER"];
            return View(); // Views/Sluzbenik/Index.cshtml
        }

        // Prečica: lista budućih polazaka (kreiranje/brisanje radi se ovde)
        public ActionResult Polasci()
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");
            return RedirectToAction("Index", "PolasciAutobusa");
        }

        // Prečica: modul za rezervacije (službenik bira polazak pa gleda rezervacije)
        public ActionResult Rezervacije()
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");
            return RedirectToAction("Index", "Rezervacija");
        }

        // Prečica: direktno na pregled rezervacija za konkretan polazak
        public ActionResult RezervacijeZaPolazak(int id)
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");
            return RedirectToAction("ByPolazak", "Rezervacija", new { id });
        }
    }
}