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
    public class PutnikRepository
    {
        private readonly string _filePath;

        public PutnikRepository()
        {
            _filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/App_Data"), "putnici.json");
        }

        public List<Putnik> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<Putnik>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Putnik>>(json, JsonSettings.DateOnlySettings())
                   ?? new List<Putnik>();
        }
        private void SaveAll(List<Putnik> putnici)
        {
            var json = JsonConvert.SerializeObject(putnici, Formatting.Indented, JsonSettings.DateOnlySettings());
            File.WriteAllText(_filePath, json);
        }
        public Putnik FindByKorisnickoIme(string username)
        {
            return GetAll().FirstOrDefault(p => p.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Putnik noviPutnik)
        {
            var putnici = GetAll();

            if (putnici.Any(p => p.KorisnickoIme.Equals(noviPutnik.KorisnickoIme, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Putnik sa datim korisničkim imenom već postoji!");
            if (putnici.Any(p => p.Jmbg == noviPutnik.Jmbg))
                throw new Exception("Putnik sa datim JMBG-om već postoji!");

            putnici.Add(noviPutnik);

            var json = JsonConvert.SerializeObject(putnici, Formatting.Indented, JsonSettings.DateOnlySettings());
            File.WriteAllText(_filePath, json);
        }

        public void AppendRezervacijaId(string username, int rezervacijaId)
        {
            var putnici = GetAll();
            var p = putnici.FirstOrDefault(x => x.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (p == null) throw new Exception("Putnik nije pronađen.");

            if (p.Rezervacije == null) p.Rezervacije = new List<int>();
            if (!p.Rezervacije.Contains(rezervacijaId))
                p.Rezervacije.Add(rezervacijaId);

            SaveAll(putnici);
        }

        /// <summary>
        /// (Opcionalno) Ukloni ID iz spiska — ako želiš da brišeš iz pregleda.
        /// Po specifikaciji je bolje ostaviti istoriju, pa ovo nije pozivano.
        /// </summary>
        public void RemoveRezervacijaId(string username, int rezervacijaId)
        {
            var putnici = GetAll();
            var p = putnici.FirstOrDefault(x => x.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (p == null) return;

            if (p.Rezervacije != null && p.Rezervacije.Contains(rezervacijaId))
                p.Rezervacije.Remove(rezervacijaId);

            SaveAll(putnici);
        }
    }
}