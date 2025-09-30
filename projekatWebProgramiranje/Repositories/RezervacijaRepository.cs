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

          
            public List<Rezervacija> GetAll()
            {
                if (!File.Exists(_filePath))
                    return new List<Rezervacija>();

                var json = File.ReadAllText(_filePath);
               
                return JsonConvert.DeserializeObject<List<Rezervacija>>(json, JsonSettings.DateTimeSettings())
                       ?? new List<Rezervacija>();
            }

          
            private void SaveAll(List<Rezervacija> lista)
            {
               
                var json = JsonConvert.SerializeObject(lista, Formatting.Indented, JsonSettings.DateTimeSettings());
                File.WriteAllText(_filePath, json);
            }


            public Rezervacija GetById(int id)
            {
                return GetAll().FirstOrDefault(r => r.Id == id);
            }
            

  
            public List<Rezervacija> GetByPutnik(string putnikKorisnickoIme)
            {
                return GetAll()
                    .Where(r => r.PutnikKorisnickoIme.Equals(putnikKorisnickoIme, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            
            public List<Rezervacija> GetByPolazak(int polazakId)
            {
                return GetAll().Where(r => r.PolazakId == polazakId).ToList();
            }

    
            public void Add(Rezervacija nova)
            {
                var lista = GetAll();

                if (lista.Any(r => r.Id == nova.Id))
                    throw new Exception("Rezervacija sa datim ID već postoji.");

                lista.Add(nova);
                SaveAll(lista);
            }

          
            public void Update(Rezervacija izmena)
            {
                var lista = GetAll();
                var stara = lista.FirstOrDefault(r => r.Id == izmena.Id);
                if (stara == null)
                    throw new Exception("Rezervacija nije pronađena.");

                stara.Status = izmena.Status;
                stara.DatumKreiranja = izmena.DatumKreiranja; 

                SaveAll(lista);
            }

         
            public void SetStatus(int rezervacijaId, StatusRezervacije status)
            {
                var lista = GetAll();
                var r = lista.FirstOrDefault(x => x.Id == rezervacijaId);
                if (r == null)
                    throw new Exception("Rezervacija nije pronađena.");

                r.Status = status;
                SaveAll(lista);
            }

           
            public int GenerateNextId(int startFrom = 1000)
            {
                var all = GetAll();
                return (all.Count == 0) ? startFrom : all.Max(r => r.Id) + 1;
            }

            
        }
    }
