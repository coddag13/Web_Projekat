using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Repositories;
using projekatWebProgramiranje.Services;
using projekatWebProgramiranje.Services.RezervacijeServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class PolasciAutobusaController : Controller
    {
        private readonly PolazakAutobusaRepository _repo = new PolazakAutobusaRepository();

        private bool NotLogged() => Session["USER"] == null;
        private bool IsSluzbenik() => (string)Session["ULOGA"] == "Sluzbenik";

        // GET: /PolasciAutobusa
        // Svi ulogovani mogu da vide listu polazaka
        public ActionResult Index()
        {
            if (NotLogged()) return RedirectToAction("Index", "Auth");
            var model = _repo.GetUpcoming();
            ViewBag.Message = TempData["msg"];
            return View(model); // Views/PolasciAutobusa/Index.cshtml
        }

        // GET: /PolasciAutobusa/Create  (samo SLUŽBENIK)
        public ActionResult Create()
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");
            return View(new PolazakAutobusa()); // Views/PolasciAutobusa/Create.cshtml
        }

        // POST: /PolasciAutobusa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PolazakAutobusa p, string datumPolaska, string ocekivaniDolazak)
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");

            try
            {
                p.DatumVrijemePolaska = ParseDateTimeStrict(datumPolaska, "Datum/Vrijeme polaska");
                p.OcekivaniDolazak = ParseDateTimeStrict(ocekivaniDolazak, "Očekivani dolazak");
                ValidatePolazak(p);

                _repo.Add(p);
                TempData["msg"] = $"Polazak #{p.Id} je kreiran.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(p);
            }
        }

        // GET: /PolasciAutobusa/Delete/5  (samo SLUŽBENIK) — prikaz potvrde
        public ActionResult Delete(int id)
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");

            var p = _repo.GetById(id);
            if (p == null)
            {
                TempData["msg"] = "Polazak nije pronađen.";
                return RedirectToAction("Index");
            }
            return View(p); // Views/PolasciAutobusa/Delete.cshtml
        }

        // POST: /PolasciAutobusa/ConfirmDelete/5  (samo SLUŽBENIK)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDelete(int id)
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");

            try
            {
                // 1) Automatski otkaži sve AKTIVNE rezervacije za ovaj polazak (specifikacija)
                var rezService = new RezervacijaService();
                rezService.OtkaziSveZaPolazak(id);

                // 2) Zatim fizički obriši polazak
                _repo.Delete(id);

                TempData["msg"] = $"Polazak #{id} je obrisan. Sve aktivne rezervacije su automatski otkazane.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ——— Helpers ———
        private static DateTime ParseDateTimeStrict(string s, string fieldName)
        {
            if (!DateTime.TryParseExact(s, "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var dt))
            {
                throw new Exception($"{fieldName} mora biti u formatu dd/MM/yyyy HH:mm.");
            }
            return dt;
        }

        private static void ValidatePolazak(PolazakAutobusa p)
        {
            if (p.Id <= 0) throw new Exception("ID mora biti pozitivan broj.");
            if (p.BrojMjesta <= 0) throw new Exception("Broj mjesta mora biti veći od 0.");
            if (p.SlobodnaMjesta < 0 || p.SlobodnaMjesta > p.BrojMjesta)
                throw new Exception("Slobodna mjesta moraju biti u opsegu [0, BrojMjesta].");
            if (p.OcekivaniDolazak < p.DatumVrijemePolaska)
                throw new Exception("Očekivani dolazak ne može biti prije datuma/vremena polaska.");
            if (string.IsNullOrWhiteSpace(p.MjestoPolaska) || string.IsNullOrWhiteSpace(p.MjestoDolaska))
                throw new Exception("Mjesto polaska i mjesto dolaska su obavezna polja.");
        }
    }
}

