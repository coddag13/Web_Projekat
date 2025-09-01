using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Models.ViewModels;
using projekatWebProgramiranje.Repositories;
using projekatWebProgramiranje.Services.RezervacijeServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class RezervacijaController : Controller
    {
        private readonly RezervacijaRepository _rezRepo = new RezervacijaRepository();
        private readonly PolazakAutobusaRepository _polRepo = new PolazakAutobusaRepository();
        private readonly PutnikRepository _putnikRepo = new PutnikRepository();
        private readonly RezervacijaService _rezService = new RezervacijaService();

        private bool NotLogged() => Session["USER"] == null;
        private bool IsPutnik() => (string)Session["ULOGA"] == "Putnik";
        private bool IsSluzbenik() => (string)Session["ULOGA"] == "Sluzbenik";

        // GET: Rezervacija
        public ActionResult Index()
        {
            if (Session["USER"] == null) return RedirectToAction("Index", "Auth");

            ViewBag.Message = TempData["msg"];
            var role = (string)Session["ULOGA"];

            // Službenik: prikaži listu budućih polazaka da izabere jedan za pregled rezervacija
            if (role == "Sluzbenik")
            {
                var polasci = _polRepo.GetUpcoming(); // PolazakAutobusaRepository
                return View(polasci);
            }

            // Putnik (i ostali): prikaži landing sa linkovima; model može biti prazna lista
            return View(new List<projekatWebProgramiranje.Models.PolazakAutobusa>());
        }

        // PUTNIK — kreiranje rezervacije (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int polazakId)
        {
            if (!IsPutnik()) return RedirectToAction("Index", "Auth");
            var username = (string)Session["USER"];
            try
            {
                var rez = _rezService.KreirajRezervaciju(username, polazakId);
                TempData["msg"] = $"Rezervacija #{rez.Id} uspješno kreirana.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Polasci", "Putnik");
        }

        // PUTNIK — otkazivanje rezervacije (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int rezervacijaId)
        {
            if (!IsPutnik()) return RedirectToAction("Index", "Auth");

            var username = (string)Session["USER"];
            try
            {
                _rezService.OtkaziRezervaciju(rezervacijaId, username);
                TempData["msg"] = $"Rezervacija #{rezervacijaId} je otkazana.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message; // npr. rok 24h pre polaska
            }
            return RedirectToAction("MyReservations");
        }

        // PUTNIK — pregled sopstvenih rezervacija + filter/sort (za ocenu 7)
        public ActionResult MyReservations(string polazak = null, string dolazak = null,
                                           string sortBy = null, string dir = "asc")
        {
            if (!IsPutnik()) return RedirectToAction("Index", "Auth");

            var username = (string)Session["USER"];
            var moje = _rezRepo.GetByPutnik(username);
            var polasci = _polRepo.GetAll().ToDictionary(p => p.Id, p => p);

            var vm = new List<PrikazRezervacije>();
            foreach (var r in moje)
            {
                if (!polasci.TryGetValue(r.PolazakId, out var p)) continue;
                vm.Add(new PrikazRezervacije
                {
                    ID = r.Id,
                    Status = r.Status,
                    DatumKreiranja = r.DatumKreiranja,
                    PolazakId = p.Id,
                    MjestoPolaska = p.MjestoPolaska,
                    MjestoDolaska = p.MjestoDolaska,
                    DatumVrijemePolaska = p.DatumVrijemePolaska,
                    OcekivaniDolazak = p.OcekivaniDolazak
                });
            }

            // filter
            if (!string.IsNullOrWhiteSpace(polazak))
                vm = vm.Where(x => x.MjestoPolaska.IndexOf(polazak, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(dolazak))
                vm = vm.Where(x => x.MjestoDolaska.IndexOf(dolazak, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            // sort
            Func<PrikazRezervacije, object> key = x => x.DatumVrijemePolaska;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "polazak": key = x => x.MjestoPolaska; break;
                    case "dolazak": key = x => x.MjestoDolaska; break;
                    case "datum": key = x => x.DatumVrijemePolaska; break;
                }
            }
            vm = (dir?.ToLower() == "desc") ? vm.OrderByDescending(key).ToList()
                                            : vm.OrderBy(key).ToList();

            ViewBag.Message = TempData["msg"];
            ViewBag.FilterPolazak = polazak;
            ViewBag.FilterDolazak = dolazak;
            ViewBag.SortBy = sortBy;
            ViewBag.Dir = dir;

            return View(vm); // Views/Rezervacija/MyReservations.cshtml
        }

        // SLUŽBENIK — pregled AKTIVNIH rezervacija za dati polazak + filter/sort (za ocenu 7)
        public ActionResult ByPolazak(int id, string jmbg = null, string ime = null, string prezime = null,
                                      string status = null, string sortBy = null, string dir = "asc")
        {
            if (!IsSluzbenik()) return RedirectToAction("Index", "Auth");

            var polazak = _polRepo.GetById(id);
            if (polazak == null)
            {
                TempData["msg"] = "Polazak nije pronađen.";
                return RedirectToAction("Index", "PolasciAutobusa");
            }

            var sve = _rezRepo.GetByPolazak(id);
            // po specifikaciji: službenik gleda AKTIVNE rezervacije; ako želiš sve, ukloni ovaj filter:
            if (string.IsNullOrWhiteSpace(status))
                sve = sve.Where(r => r.Status == StatusRezervacije.Aktivna).ToList();

            // spoji sa putnikom
            var putnici = _putnikRepo.GetAll().ToDictionary(p => p.KorisnickoIme, p => p);

            var list = new List<SluzbenikRezervacijaVM>();
            foreach (var r in sve)
            {
                if (!putnici.TryGetValue(r.PutnikKorisnickoIme, out var p)) continue;
                list.Add(new SluzbenikRezervacijaVM
                {
                    RezervacijaId = r.Id,
                    PutnikKorisnickoIme = p.KorisnickoIme,
                    Jmbg = p.Jmbg,
                    Ime = p.Ime,
                    Prezime = p.Prezime,
                    Status = r.Status,
                    PolazakId = id
                });
            }

            // filteri
            if (!string.IsNullOrWhiteSpace(jmbg))
                list = list.Where(x => x.Jmbg.Contains(jmbg)).ToList();
            if (!string.IsNullOrWhiteSpace(ime))
                list = list.Where(x => x.Ime.IndexOf(ime, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(prezime))
                list = list.Where(x => x.Prezime.IndexOf(prezime, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<StatusRezervacije>(status, true, out var st))
                list = list.Where(x => x.Status == st).ToList();

            // sort
            Func<SluzbenikRezervacijaVM, object> key2 = x => x.Jmbg;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "jmbg": key2 = x => x.Jmbg; break;
                    case "ime": key2 = x => x.Ime; break;
                    case "prezime": key2 = x => x.Prezime; break;
                    case "status": key2 = x => x.Status; break;
                }
            }
            list = (dir?.ToLower() == "desc") ? list.OrderByDescending(key2).ToList()
                                              : list.OrderBy(key2).ToList();

            ViewBag.PolazakOpis = $"{polazak.MjestoPolaska} → {polazak.MjestoDolaska} | " +
                                  $"{polazak.DatumVrijemePolaska:dd/MM/yyyy HH:mm}";
            ViewBag.PolazakId = id;

            return View(list); // Views/Rezervacija/ByPolazak.cshtml
        }
    }
}