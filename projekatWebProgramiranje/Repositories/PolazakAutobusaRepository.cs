using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Helpers;

namespace projekatWebProgramiranje.Repositories
{
    public class PolazakAutobusaRepository
    {
        private readonly string _filePath;

        public PolazakAutobusaRepository()
        {
            _filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/App_Data"), "polasci.json");
        }

        public List<PolazakAutobusa> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<PolazakAutobusa>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<PolazakAutobusa>>(json, JsonSettings.DateTimeSettings())
                   ?? new List<PolazakAutobusa>();
        }

        private void SaveAll(List<PolazakAutobusa> polasci)
        {
            var json = JsonConvert.SerializeObject(polasci, Formatting.Indented, JsonSettings.DateTimeSettings());
            File.WriteAllText(_filePath, json);
        }

        public PolazakAutobusa GetById(int id) => GetAll().FirstOrDefault(p => p.Id == id);

        public void Add(PolazakAutobusa novi)
        {
            var polasci = GetAll();

            if (polasci.Any(p => p.Id == novi.Id))
                throw new Exception("Polazak sa datim ID već postoji.");
            if (novi.BrojMjesta <= 0)
                throw new Exception("Broj mesta mora biti veći od 0.");
            if (novi.SlobodnaMjesta < 0 || novi.SlobodnaMjesta > novi.BrojMjesta)
                throw new Exception("Slobodna mesta moraju biti u opsegu [0, BrojMesta].");
            if (novi.OcekivaniDolazak < novi.DatumVrijemePolaska)
                throw new Exception("Očekivani dolazak ne može biti pre polaska.");

            polasci.Add(novi);
            SaveAll(polasci);
        }

        public void Update(PolazakAutobusa izmena)
        {
            var polasci = GetAll();
            var stari = polasci.FirstOrDefault(p => p.Id == izmena.Id);
            if (stari == null) throw new Exception("Polazak nije pronađen.");

            if (izmena.BrojMjesta <= 0)
                throw new Exception("Broj mesta mora biti veći od 0.");
            if (izmena.SlobodnaMjesta < 0 || izmena.SlobodnaMjesta > izmena.BrojMjesta)
                throw new Exception("Slobodna mesta moraju biti u opsegu [0, BrojMesta].");
            if (izmena.OcekivaniDolazak < izmena.DatumVrijemePolaska)
                throw new Exception("Očekivani dolazak ne može biti pre polaska.");

            stari.DatumVrijemePolaska = izmena.DatumVrijemePolaska;
            stari.OcekivaniDolazak = izmena.OcekivaniDolazak;
            stari.MjestoPolaska = izmena.MjestoPolaska;
            stari.MjestoDolaska = izmena.MjestoDolaska;
            stari.BrojMjesta = izmena.BrojMjesta;
            stari.SlobodnaMjesta = izmena.SlobodnaMjesta;

            SaveAll(polasci);
        }

        public void Delete(int id)
        {
            var polasci = GetAll();
            var polazak = polasci.FirstOrDefault(p => p.Id == id);
            if (polazak == null) throw new Exception("Polazak nije pronađen.");

            polasci.Remove(polazak);
            SaveAll(polasci);
        }

        public List<PolazakAutobusa> GetUpcoming(DateTime? from = null)
        {
            var start = from ?? DateTime.Now;
            return GetAll().Where(p => p.DatumVrijemePolaska >= start).OrderBy(p => p.DatumVrijemePolaska).ToList();
        }
    }
}