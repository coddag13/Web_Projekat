using projekatWebProgramiranje.Repositories;
using projekatWebProgramiranje.Services.RezervacijeServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using projekatWebProgramiranje.Models;

namespace projekatWebProgramiranje.Controllers
{
    public class PutnikController : Controller
    {
        private readonly PolazakAutobusaRepository _polRepo = new PolazakAutobusaRepository();
        private readonly RezervacijaRepository _rezRepo = new RezervacijaRepository();
        private readonly RezervacijaService _rezService = new RezervacijaService();

        private bool NotPutnik() => (string)Session["ULOGA"] != "Putnik";

        // GET: Putnik
        public ActionResult Index()
        {
            if (NotPutnik()) return RedirectToAction("Index", "Auth");
            ViewBag.User = Session["USER"];
            return View(); // Views/Putnik/Index.cshtml
        }

        // GET: Putnik/Polasci
        public ActionResult Polasci()
        {
            if ((string)Session["ULOGA"] != "Putnik") return RedirectToAction("Index", "Auth");
            var model = new PolazakAutobusaRepository().GetUpcoming();
            ViewBag.Message = TempData["msg"];
            return View(model);
        }

        // POST: Putnik/Rezervisi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Rezervisi(int polazakId)
        {
            if (NotPutnik()) return RedirectToAction("Index", "Auth");

            var username = (string)Session["USER"];
            try
            {
                var rez = _rezService.KreirajRezervaciju(username, polazakId);
                TempData["msg"] = $"Rezervacija #{rez.Id} uspešno kreirana.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Polasci");
        }

        // GET: Putnik/MojeRezervacije
        public ActionResult MojeRezervacije(string polazak = null, string dolazak = null,
                                            string sortBy = null, string dir = "asc")
        {
            if (NotPutnik()) return RedirectToAction("Index", "Auth");

            var username = (string)Session["USER"];
            var moje = _rezRepo.GetByPutnik(username);

            var polasci = _polRepo.GetAll().ToDictionary(p => p.Id, p => p);

            var vm = new List<Models.ViewModels.PrikazRezervacije>();
            foreach (var r in moje)
            {
                if (!polasci.TryGetValue(r.PolazakId, out var p)) continue;
                vm.Add(new Models.ViewModels.PrikazRezervacije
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

            // filtriranje
            if (!string.IsNullOrWhiteSpace(polazak))
                vm = vm.Where(x => x.MjestoPolaska.IndexOf(polazak, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(dolazak))
                vm = vm.Where(x => x.MjestoDolaska.IndexOf(dolazak, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            // sortiranje
            Func<Models.ViewModels.PrikazRezervacije, object> keySelector = x => x.DatumVrijemePolaska;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "polazak": keySelector = x => x.MjestoPolaska; break;
                    case "dolazak": keySelector = x => x.MjestoDolaska; break;
                    case "datum": keySelector = x => x.DatumVrijemePolaska; break;
                }
            }
            vm = (dir?.ToLower() == "desc") ? vm.OrderByDescending(keySelector).ToList()
                                            : vm.OrderBy(keySelector).ToList();

            ViewBag.Message = TempData["msg"];
            ViewBag.FilterPolazak = polazak;
            ViewBag.FilterDolazak = dolazak;
            ViewBag.SortBy = sortBy;
            ViewBag.Dir = dir;

            return View(vm);
        }

        // POST: Putnik/Otkazi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Otkazi(int rezervacijaId)
        {
            if (NotPutnik()) return RedirectToAction("Index", "Auth");

            var username = (string)Session["USER"];
            try
            {
                _rezService.OtkaziRezervaciju(rezervacijaId, username);
                TempData["msg"] = $"Rezervacija #{rezervacijaId} je otkazana.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("MojeRezervacije");
        }
    }
}
