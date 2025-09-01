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
    public class AdministratorRepository
    {
        private readonly string _filePath;

        public AdministratorRepository()
        {
            _filePath = Path.Combine(System.Web.HttpContext.Current.Server.MapPath("~/App_Data"), "administratori.json");
        }

        public List<Administrator> GetAll()
        {
            if (!File.Exists(_filePath)) return new List<Administrator>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Administrator>>(json, JsonSettings.DateOnlySettings())
                   ?? new List<Administrator>();
        }

        public bool ValidateCredentials(string username, string password)
        {
            var admin = GetAll().FirstOrDefault(a =>
                a.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
            return admin != null && admin.Sifra == password;
        }

        public Administrator GetByKorisnickoIme(string username)
        {
            return GetAll().FirstOrDefault(a => a.KorisnickoIme.Equals(username, StringComparison.OrdinalIgnoreCase));
        }
    }
}