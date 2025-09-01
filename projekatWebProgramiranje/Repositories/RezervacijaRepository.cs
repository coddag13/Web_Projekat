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
        public class RezervacijaRepository
        {
            private readonly string _filePath;

            public RezervacijaRepository()
            {
                _filePath = Path.Combine(
                    System.Web.HttpContext.Current.Server.MapPath("~/App_Data"),
                    "rezervacije.json"
                );
            }

            // Učitavanje
            public List<Rezervacija> GetAll()
            {
                if (!File.Exists(_filePath))
                    return new List<Rezervacija>();

                var json = File.ReadAllText(_filePath);
                // ⬇⬇ ključna izmena: koristimo centralizovane settings (dd/MM/yyyy HH:mm + enum kao string)
                return JsonConvert.DeserializeObject<List<Rezervacija>>(json, JsonSettings.DateTimeSettings())
                       ?? new List<Rezervacija>();
            }

            // Sačuvaj sve
            private void SaveAll(List<Rezervacija> lista)
            {
                // ⬇⬇ ključna izmena: pišemo nazad u istom formatu
                var json = JsonConvert.SerializeObject(lista, Formatting.Indented, JsonSettings.DateTimeSettings());
                File.WriteAllText(_filePath, json);
            }

            // Pretraga rezervacije
            public Rezervacija GetById(int id)
            {
                return GetAll().FirstOrDefault(r => r.Id == id);
            }

            // Rezervacije za datog putnika
            public List<Rezervacija> GetByPutnik(string putnikKorisnickoIme)
            {
                return GetAll()
                    .Where(r => r.PutnikKorisnickoIme.Equals(putnikKorisnickoIme, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Rezervacije za dati polazak
            public List<Rezervacija> GetByPolazak(int polazakId)
            {
                return GetAll().Where(r => r.PolazakId == polazakId).ToList();
            }

            // Dodavanje
            public void Add(Rezervacija nova)
            {
                var lista = GetAll();

                if (lista.Any(r => r.Id == nova.Id))
                    throw new Exception("Rezervacija sa datim ID već postoji.");

                lista.Add(nova);
                SaveAll(lista);
            }

            // Ažuriranje
            public void Update(Rezervacija izmena)
            {
                var lista = GetAll();
                var stara = lista.FirstOrDefault(r => r.Id == izmena.Id);
                if (stara == null)
                    throw new Exception("Rezervacija nije pronađena.");

                stara.Status = izmena.Status;
                stara.DatumKreiranja = izmena.DatumKreiranja; // ostavljeno radi fleksibilnosti

                SaveAll(lista);
            }

            // Postavljanje statusa
            public void SetStatus(int rezervacijaId, StatusRezervacije status)
            {
                var lista = GetAll();
                var r = lista.FirstOrDefault(x => x.Id == rezervacijaId);
                if (r == null)
                    throw new Exception("Rezervacija nije pronađena.");

                r.Status = status;
                SaveAll(lista);
            }

            // Kreiranje id za rezervacije
            public int GenerateNextId(int startFrom = 1000)
            {
                var all = GetAll();
                return (all.Count == 0) ? startFrom : all.Max(r => r.Id) + 1;
            }

            
        }
    }
