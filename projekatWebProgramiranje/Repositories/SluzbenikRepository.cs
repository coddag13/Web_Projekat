using Newtonsoft.Json;
using projekatWebProgramiranje.Helpers;
using projekatWebProgramiranje.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Repositories
{
    public class SluzbenikRepository
    {
        private readonly string _filePath;

        public SluzbenikRepository()
        {
            _filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/App_Data"), "sluzbenici.json");
        }

        public List<Sluzbenik> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<Sluzbenik>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Sluzbenik>>(json, JsonSettings.DateOnlySettings())
                   ?? new List<Sluzbenik>();
        }

        private void SaveAll(List<Sluzbenik> sluzbenici)
        {
            var json = JsonConvert.SerializeObject(sluzbenici, Formatting.Indented, JsonSettings.DateOnlySettings());
            File.WriteAllText(_filePath, json);
        }

        public Sluzbenik FindByKorisnickoIme(string username)
        {
            return GetAll().FirstOrDefault(s => s.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public Sluzbenik FindByJmbg(string jmbg) => GetAll().FirstOrDefault(s => s.Jmbg == jmbg);

        public Sluzbenik FindByEmail(string email)
            => GetAll().FirstOrDefault(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        public void Add(Sluzbenik novi)
        {
            var sl = GetAll();
            if (sl.Any(s => s.KorisnickoIme.Equals(novi.KorisnickoIme, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Službenik sa datim korisničkim imenom već postoji.");
            if (sl.Any(s => s.Jmbg == novi.Jmbg))
                throw new Exception("Službenik sa datim JMBG već postoji.");
            if (sl.Any(s => s.Email.Equals(novi.Email, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Službenik sa datim email-om već postoji.");

            sl.Add(novi);
            SaveAll(sl);
        }

        public void Update(Sluzbenik izmena)
        {
            var sl = GetAll();
            var stari = sl.FirstOrDefault(s => s.KorisnickoIme.Equals(izmena.KorisnickoIme, StringComparison.OrdinalIgnoreCase));
            if (stari == null) throw new Exception("Službenik nije pronađen.");

            if (sl.Any(s => !s.KorisnickoIme.Equals(stari.KorisnickoIme, StringComparison.OrdinalIgnoreCase) &&
                            s.Email.Equals(izmena.Email, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("E-mail adresa je već zauzeta.");

            // Ne mijenjamo KorisnickoIme i JMBG
            stari.Sifra = izmena.Sifra;
            stari.Ime = izmena.Ime;
            stari.Prezime = izmena.Prezime;
            stari.DatumRodjenja = izmena.DatumRodjenja;
            stari.Email = izmena.Email;
            stari.Blokiran = izmena.Blokiran;

            SaveAll(sl);
        }

        public void SetBlokiran(string username, bool blokiran)
        {
            var sl = GetAll();
            var s = sl.FirstOrDefault(x => x.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (s == null) throw new Exception("Službenik nije pronađen.");

            s.Blokiran = blokiran;
            SaveAll(sl);
        }
    }
}