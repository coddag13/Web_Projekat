using projekatWebProgramiranje.Models;
using projekatWebProgramiranje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Services.RezervacijeServices
{
    public class RezervacijaService
    {
        private readonly RezervacijaRepository _rezRepo;
        private readonly PolazakAutobusaRepository _polRepo;
        private readonly PutnikRepository _putnikRepo = new PutnikRepository();

        public RezervacijaService()
        {
            _rezRepo = new RezervacijaRepository();
            _polRepo = new PolazakAutobusaRepository();
        }

        //Kreiranje rezervacije
        public Rezervacija KreirajRezervaciju(string putnikKorisnickoIme, int polazakId)
        {
            if (string.IsNullOrWhiteSpace(putnikKorisnickoIme))
                throw new Exception("Nije prosleđeno korisničko ime putnika.");

            var polazak = _polRepo.GetById(polazakId);
            if (polazak == null)
                throw new Exception("Polazak ne postoji.");

            if (polazak.DatumVrijemePolaska <= DateTime.Now)
                throw new Exception("Nije moguće rezervisati polazak koji je već krenuo ili je u prošlosti.");

            if (polazak.SlobodnaMjesta <= 0)
                throw new Exception("Nema slobodnih mesta za izabrani polazak.");

            
            var postojece = _rezRepo.GetByPutnik(putnikKorisnickoIme)
                                    .Any(r => r.PolazakId == polazakId && r.Status == StatusRezervacije.Aktivna);
            if (postojece)
                throw new Exception("Već postoji aktivna rezervacija ovog putnika za izabrani polazak.");

            
            polazak.SlobodnaMjesta -= 1;
            _polRepo.Update(polazak);

            
            var newId = _rezRepo.GenerateNextId(1000);
            var nova = new Rezervacija
            {
                Id = newId,
                PutnikKorisnickoIme = putnikKorisnickoIme,
                PolazakId = polazakId,
                Status = StatusRezervacije.Aktivna,
                DatumKreiranja = DateTime.Now
            };

            _rezRepo.Add(nova);

            _putnikRepo.AppendRezervacijaId(putnikKorisnickoIme, nova.Id);

            return nova;
        }

        //Otkazivanje rezervacije
        public void OtkaziRezervaciju(int rezervacijaId, string putnikKorisnickoIme)
        {
            var rez = _rezRepo.GetById(rezervacijaId);
            if (rez == null)
                throw new Exception("Rezervacija ne postoji.");

            if (!rez.PutnikKorisnickoIme.Equals(putnikKorisnickoIme, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Nije dozvoljeno otkazivanje rezervacije drugog korisnika.");

            if (rez.Status == StatusRezervacije.Otkazana)
                throw new Exception("Rezervacija je već otkazana.");

            var polazak = _polRepo.GetById(rez.PolazakId);
            if (polazak == null)
                throw new Exception("Povezani polazak ne postoji.");

            // Pravilo 24h
            var limit = polazak.DatumVrijemePolaska.AddHours(-24);
            if (DateTime.Now > limit)
                throw new Exception("Rezervaciju je moguće otkazati najkasnije 24h pre polaska.");

            
            rez.Status = StatusRezervacije.Otkazana;
            _rezRepo.Update(rez);

            
            if (polazak.SlobodnaMjesta < polazak.BrojMjesta)
            {
                polazak.SlobodnaMjesta += 1;
                _polRepo.Update(polazak);
            }
        }

        //Kod brisanja cijelog polaska
        public void OtkaziSveZaPolazak(int polazakId)
        {
            var sve = _rezRepo.GetByPolazak(polazakId)
                              .Where(r => r.Status == StatusRezervacije.Aktivna)
                              .ToList();

            foreach (var r in sve)
            {
                r.Status = StatusRezervacije.Otkazana;
                _rezRepo.Update(r);
            }
        }

        

        public List<Rezervacija> SveZaPutnika(string putnikKorisnickoIme)
            => _rezRepo.GetByPutnik(putnikKorisnickoIme);

        public List<Rezervacija> SveZaPolazak(int polazakId)
            => _rezRepo.GetByPolazak(polazakId: polazakId);

        public Rezervacija NadjiPoId(int rezervacijaId)
            => _rezRepo.GetById(rezervacijaId);
    }
}
