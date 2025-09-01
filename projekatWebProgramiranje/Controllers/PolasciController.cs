using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class PolasciController : Controller
    {
        private readonly PolazakAutobusaRepository _repo = new PolazakAutobusaRepository();

        private bool NotLogged() => Session["USER"] == null;
        private bool NotAdmin() => (string)Session["ULOGA"] != "Admin";

        // GET: /PolasciAutobusa
        // Svi ulogovani mogu da vide listu (putnik, službenik, admin)
        public ActionResult Index()
        {
            if (NotLogged()) return RedirectToAction("Index", "Auth");
            var model = _repo.GetUpcoming();
            ViewBag.Message = TempData["msg"];
            return View(model);
        }

        // GET: /PolasciAutobusa/Create   (samo admin)
        public ActionResult Create()
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");
            return View(new PolazakAutobusa());
        }

        // POST: /PolasciAutobusa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PolazakAutobusa p, string datumPolaska, string ocekivaniDolazak)
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");

            try
            {
                // Parsiranje datuma iz inputa (dd/MM/yyyy HH:mm)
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

        // GET: /PolasciAutobusa/Edit/5   (samo admin)
        public ActionResult Edit(int id)
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");

            var p = _repo.GetById(id);
            if (p == null)
            {
                TempData["msg"] = "Polazak nije pronađen.";
                return RedirectToAction("Index");
            }
            return View(p);
        }

        // POST: /PolasciAutobusa/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PolazakAutobusa p, string datumPolaska, string ocekivaniDolazak)
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");

            try
            {
                p.DatumVrijemePolaska = ParseDateTimeStrict(datumPolaska, "Datum/Vrijeme polaska");
                p.OcekivaniDolazak = ParseDateTimeStrict(ocekivaniDolazak, "Očekivani dolazak");

                ValidatePolazak(p, isEdit: true);

                _repo.Update(p);
                TempData["msg"] = $"Polazak #{p.Id} je ažuriran.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(p);
            }
        }

        // GET: /PolasciAutobusa/Delete/5 (potvrda)  — admin
        public ActionResult Delete(int id)
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");

            var p = _repo.GetById(id);
            if (p == null)
            {
                TempData["msg"] = "Polazak nije pronađen.";
                return RedirectToAction("Index");
            }
            return View(p);
        }

        // POST: /PolasciAutobusa/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDelete(int id)
        {
            if (NotAdmin()) return RedirectToAction("Index", "Auth");

            try
            {
                // Ako u projektu brišeš polazak → prethodno otkaži sve njegove aktivne rezervacije (u servisu)
                // new RezervacijaService().OtkaziSveZaPolazak(id);
                _repo.Delete(id);
                TempData["msg"] = $"Polazak #{id} je obrisan.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        // ————— Helpers —————
        private static DateTime ParseDateTimeStrict(string s, string fieldName)
        {
            if (!DateTime.TryParseExact(s, "dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.None, out var dt))
                throw new Exception($"{fieldName} mora biti u formatu dd/MM/yyyy HH:mm.");
            return dt;
        }

        private static void ValidatePolazak(PolazakAutobusa p, bool isEdit = false)
        {
            if (p.Id <= 0 && !isEdit) throw new Exception("ID mora biti pozitivan broj.");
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
