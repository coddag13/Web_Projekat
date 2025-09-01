using projekatWebProgramiranje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Services.AuthServices
{
    public class LoginService
    {
        private readonly AdministratorRepository _adminRepo;
        private readonly SluzbenikRepository _sluzRepo;
        private readonly PutnikRepository _putnikRepo;

        public LoginService()
        {
            _adminRepo = new AdministratorRepository();
            _sluzRepo = new SluzbenikRepository();
            _putnikRepo = new PutnikRepository();
        }

        /// <summary>
        /// Rezultat logovanja.
        /// </summary>
        public class LoginResult
        {
            /// <summary>Da li je prijava uspešna.</summary>
            public bool Success { get; set; }

            /// <summary>Uloga prijavljenog korisnika: "Admin", "Sluzbenik", "Putnik". Prazno ako nije uspeh.</summary>
            public string Role { get; set; }

            /// <summary>Korisničko ime. Prazno ako nije uspeh.</summary>
            public string Username { get; set; }

            /// <summary>Opis greške ili informativna poruka.</summary>
            public string Message { get; set; }
        }

        /// <summary>
        /// Pokušaj prijave. Vraća LoginResult sa ulogom i porukom.
        /// Redosled: Admin -> Službenik (uz provere blokade) -> Putnik.
        /// </summary>
        public LoginResult Login(string username, string password)
        {
            // Osnovne validacije unosa
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return new LoginResult
                {
                    Success = false,
                    Role = string.Empty,
                    Username = string.Empty,
                    Message = "Unesite korisničko ime i lozinku."
                };
            }

            // 1) Administrator
            // Dozvoljen login samo ako kredencijali odgovaraju zapisu u administratori.json
            if (_adminRepo.ValidateCredentials(username, password))
            {
                return new LoginResult
                {
                    Success = true,
                    Role = "Admin",
                    Username = username,
                    Message = "Uspešna prijava kao administrator."
                };
            }

            // 2) Službenik
            var sluzbenik = _sluzRepo.FindByKorisnickoIme(username);
            if (sluzbenik != null)
            {
                if (!string.Equals(sluzbenik.Sifra, password, StringComparison.Ordinal))
                {
                    return new LoginResult
                    {
                        Success = false,
                        Role = string.Empty,
                        Username = string.Empty,
                        Message = "Pogrešna lozinka."
                    };
                }

                if (sluzbenik.Blokiran)
                {
                    return new LoginResult
                    {
                        Success = false,
                        Role = string.Empty,
                        Username = string.Empty,
                        Message = "Nalog službenika je blokiran. Obratite se administratoru."
                    };
                }

                return new LoginResult
                {
                    Success = true,
                    Role = "Sluzbenik",
                    Username = username,
                    Message = "Uspešna prijava kao službenik."
                };
            }

            // 3) Putnik
            var putnik = _putnikRepo.FindByKorisnickoIme(username);
            if (putnik != null)
            {
                if (!string.Equals(putnik.Sifra, password, StringComparison.Ordinal))
                {
                    return new LoginResult
                    {
                        Success = false,
                        Role = string.Empty,
                        Username = string.Empty,
                        Message = "Pogrešna lozinka."
                    };
                }

                return new LoginResult
                {
                    Success = true,
                    Role = "Putnik",
                    Username = username,
                    Message = "Uspešna prijava kao putnik."
                };
            }

            // Nije pronađen ni u jednoj ulozi
            return new LoginResult
            {
                Success = false,
                Role = string.Empty,
                Username = string.Empty,
                Message = "Korisnički nalog ne postoji."
            };
        }
    }
}