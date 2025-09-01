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
    }
}