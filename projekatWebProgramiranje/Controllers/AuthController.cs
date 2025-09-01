using projekatWebProgramiranje.Services.AuthServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class AuthController : Controller
    {
        // GET: Auth
        public ActionResult Index()
        {
            return View();
        }
        // GET: Auth/Register (prikaz forme)
        public ActionResult Register()
        {
            return View();
        }

        // POST: Auth/Register
        [HttpPost]
        public ActionResult Register(
            string korisnickoIme,
            string sifra,
            string jmbg,
            string ime,
            string prezime,
            string datumRodjenja,
            string email,
            string brojPasosa)
        {
            var service = new RegisterService();
            var result = service.RegisterPutnik(
                korisnickoIme, sifra, jmbg, ime, prezime, datumRodjenja, email, brojPasosa
            );

            if (!result.Success)
            {
                ViewBag.Message = result.Message;
                return View();
            }

            // nakon registracije odmah setujemo sesiju
            Session["USER"] = result.RegisteredUsername;
            Session["ULOGA"] = "Putnik";

            return RedirectToAction("Index", "Home");
        }

        // POST: Auth/Login
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var service = new Services.AuthServices.LoginService();
            var result = service.Login(username, password);

            if (!result.Success)
            {
                ViewBag.Message = result.Message;
                return View("Index"); // ostaje na loginu sa porukom
            }

            // setuj sesiju za ostatak aplikacije
            Session["USER"] = result.Username;
            Session["ULOGA"] = result.Role;

            // ➜ redirect po ulozi:
            if (result.Role == "Admin") return RedirectToAction("Index", "Admin");
            if (result.Role == "Sluzbenik") return RedirectToAction("Index", "Sluzbenici");
            /* Putnik */
            return RedirectToAction("Index", "Putnik");
            // ili: return RedirectToAction("Polasci","Putnik"); ako želiš da prvo vidi listu polazaka
        }

        public ActionResult Logout()
        {
            Session["USER"] = null;
            Session["ULOGA"] = null;
            return View("Index"); // vrati na login formu
        }
    }
}