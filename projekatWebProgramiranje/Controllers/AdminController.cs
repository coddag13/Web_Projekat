using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace projekatWebProgramiranje.Controllers
{
    public class AdminController : Controller
    {
        private readonly SluzbenikRepository _repo = new SluzbenikRepository();

        private bool NotLogged() => Session["USER"] == null;
        private bool IsAdmin() => (string)Session["ULOGA"] == "Admin";

        // Admin home
        public ActionResult Index()
        {
            if (NotLogged() || !IsAdmin()) return RedirectToAction("Index", "Auth");
            ViewBag.Message = TempData["msg"];
            ViewBag.Admin = (string)Session["USER"];
            return View();
        }

        // Pregled službenika (sa opcijom filter/sort)
        public ActionResult Sluzbenici(string jmbg = null, string ime = null, string prezime = null,
                                       string email = null, string sortBy = null, string dir = "asc")
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");

            var list = _repo.GetAll();

            // filteri
            if (!string.IsNullOrWhiteSpace(jmbg))
                list = list.Where(s => s.Jmbg.Contains(jmbg)).ToList();
            if (!string.IsNullOrWhiteSpace(ime))
                list = list.Where(s => s.Ime.IndexOf(ime, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(prezime))
                list = list.Where(s => s.Prezime.IndexOf(prezime, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrWhiteSpace(email))
                list = list.Where(s => s.Email.IndexOf(email, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            // sortiranje
            Func<Sluzbenik, object> key = s => s.Jmbg;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "jmbg": key = s => s.Jmbg; break;
                    case "ime": key = s => s.Ime; break;
                    case "prezime": key = s => s.Prezime; break;
                    case "datum": key = s => s.DatumRodjenja; break;
                    case "email": key = s => s.Email; break;
                }
            }
            list = (dir?.ToLower() == "desc") ? list.OrderByDescending(key).ToList()
                                              : list.OrderBy(key).ToList();

            ViewBag.Message = TempData["msg"];
            return View(list);
        }

        // GET: Kreiranje
        public ActionResult CreateSluzbenik()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");
            return View(new Sluzbenik());
        }

        // POST: Kreiranje
        [HttpPost]
        public ActionResult CreateSluzbenik(Sluzbenik s, string datumRodjenja)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");
            try
            {
                s.DatumRodjenja = ParseDateStrict(datumRodjenja, "Datum rođenja");
                ValidateCreate(s);
                _repo.Add(s);
                TempData["msg"] = $"Službenik {s.Ime} {s.Prezime} dodat.";
                return RedirectToAction("Sluzbenici");
            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View(s);
            }
        }

        // GET: Izmena
        public ActionResult EditSluzbenik(string username)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");

            var s = _repo.FindByKorisnickoIme(username);
            if (s == null)
            {
                TempData["msg"] = "Službenik nije pronađen.";
                return RedirectToAction("Sluzbenici");
            }
            return View(s);
        }

        // POST: Izmena
        [HttpPost]
        public ActionResult EditSluzbenik(string korisnickoIme, string sifra, string ime,
                                          string prezime, string email, string datumRodjenja)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");
            try
            {
                var stari = _repo.FindByKorisnickoIme(korisnickoIme);
                if (stari == null) throw new Exception("Službenik nije pronađen.");

                var noviDatum = ParseDateStrict(datumRodjenja, "Datum rođenja");
                if (!IsValidEmail(email)) throw new Exception("Neispravan email format.");
                if (_repo.FindByEmail(email) != null && !stari.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Email već postoji.");

                // menjamo samo dozvoljena polja
                stari.Sifra = sifra;
                stari.Ime = ime;
                stari.Prezime = prezime;
                stari.Email = email;
                stari.DatumRodjenja = noviDatum;

                _repo.Update(stari);
                TempData["msg"] = "Podaci ažurirani.";
                return RedirectToAction("Sluzbenici");
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
                return RedirectToAction("EditSluzbenik", new { username = korisnickoIme });
            }
        }

        // Blokiranje
        [HttpPost]
        public ActionResult Blokiraj(string username)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");
            try
            {
                _repo.SetBlokiran(username, true);
                TempData["msg"] = $"Službenik {username} blokiran.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Sluzbenici");
        }

        // Odblokiranje
        [HttpPost]
        public ActionResult Odblokiraj(string username)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Auth");
            try
            {
                _repo.SetBlokiran(username, false);
                TempData["msg"] = $"Službenik {username} odblokiran.";
            }
            catch (Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return RedirectToAction("Sluzbenici");
        }

        // Helpers
        private static DateTime ParseDateStrict(string s, string field)
        {
            if (!DateTime.TryParseExact(s, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var dt))
                throw new Exception($"{field} mora biti u formatu dd/MM/yyyy.");
            return dt;
        }

        private static bool IsValidEmail(string email)
        {
            try { var _ = new MailAddress(email); return true; }
            catch { return false; }
        }

        private void ValidateCreate(Sluzbenik s)
        {
            if (string.IsNullOrWhiteSpace(s.KorisnickoIme)) throw new Exception("Korisničko ime je obavezno.");
            if (string.IsNullOrWhiteSpace(s.Sifra)) throw new Exception("Šifra je obavezna.");
            if (string.IsNullOrWhiteSpace(s.Jmbg) || s.Jmbg.Length != 13 || !s.Jmbg.All(char.IsDigit))
                throw new Exception("JMBG mora imati 13 cifara.");
            if (!IsValidEmail(s.Email)) throw new Exception("Neispravan email.");

            if (_repo.FindByKorisnickoIme(s.KorisnickoIme) != null)
                throw new Exception("Korisničko ime već postoji.");
            if (_repo.FindByJmbg(s.Jmbg) != null)
                throw new Exception("JMBG već postoji.");
            if (_repo.FindByEmail(s.Email) != null)
                throw new Exception("Email već postoji.");
        }
    }
}