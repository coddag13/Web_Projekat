using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace projekatWebProgramiranje.Services.AuthServices
{
    public class RegisterService
    {
        private readonly PutnikRepository _putnikRepo;

        public RegisterService()
        {
            _putnikRepo = new PutnikRepository();
        }

        public class RegisterResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public string RegisteredUsername { get; set; }
        }

        
        public RegisterResult RegisterPutnik(
            string korisnickoIme,
            string sifra,
            string jmbg,
            string ime,
            string prezime,
            string datumRodjenja_ddMMyyyy,
            string email,
            string brojPasosa)
        {
            
            if (string.IsNullOrWhiteSpace(korisnickoIme) ||
                string.IsNullOrWhiteSpace(sifra) ||
                string.IsNullOrWhiteSpace(jmbg) ||
                string.IsNullOrWhiteSpace(ime) ||
                string.IsNullOrWhiteSpace(prezime) ||
                string.IsNullOrWhiteSpace(datumRodjenja_ddMMyyyy) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(brojPasosa))
            {
                return Fail("Sva polja su obavezna.");
            }

            // JMBG: 13 cifara
            if (!IsValidJmbg(jmbg))
                return Fail("JMBG mora sadržati tačno 13 numeričkih karaktera.");

            // Datum rođenja: dd/MM/yyyy 
            if (!TryParseDate(datumRodjenja_ddMMyyyy, out var datumRodjenja))
                return Fail("Datum rođenja mora biti u formatu dd/MM/yyyy.");

            
            if (!IsValidEmail(email))
                return Fail("Email nije ispravnog formata.");

            // Jedinstvenost
            var vecPostojiKorisnik = _putnikRepo.FindByKorisnickoIme(korisnickoIme);
            if (vecPostojiKorisnik != null)
                return Fail("Korisničko ime je već zauzeto.");

            var svi = _putnikRepo.GetAll();
            foreach (var p in svi)
            {
                if (p.Jmbg == jmbg)
                    return Fail("JMBG je već registrovan.");
            }

            
            var novi = new Putnik
            {
                KorisnickoIme = korisnickoIme,
                Sifra = sifra,
                Jmbg = jmbg,
                Ime = ime,
                Prezime = prezime,
                DatumRodjenja = datumRodjenja,
                Email = email,
                BrojPasosa = brojPasosa
                
            };

            try
            {
                _putnikRepo.Add(novi);
            }
            catch (Exception ex)
            {
                return Fail($"Greška pri upisu: {ex.Message}");
            }

            return new RegisterResult
            {
                Success = true,
                Message = "Registracija uspešna.",
                RegisteredUsername = korisnickoIme
            };
        }

        // —————————————————— Helpers ——————————————————

        private static bool IsValidJmbg(string jmbg)
        {
            if (string.IsNullOrWhiteSpace(jmbg)) return false;
            if (jmbg.Length != 13) return false;
            foreach (var ch in jmbg)
                if (ch < '0' || ch > '9') return false;
            return true;
        }

        private static bool TryParseDate(string ddMMyyyy, out DateTime result)
        {
            //dd/MM/yyyy
            return DateTime.TryParseExact(
                ddMMyyyy,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result
            );
        }

        private static bool IsValidEmail(string email)
        {
            
            if (string.IsNullOrWhiteSpace(email)) return false;
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        private static RegisterResult Fail(string msg) => new RegisterResult
        {
            Success = false,
            Message = msg,
            RegisteredUsername = string.Empty
        };
    }
}
