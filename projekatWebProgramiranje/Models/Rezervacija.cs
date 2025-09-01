using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models
{
    public class Rezervacija
    {
        public int Id { get; set; }                     // jedinstven 
        public string PutnikKorisnickoIme { get; set; } 
        public int PolazakId { get; set; }              
        public StatusRezervacije Status { get; set; }              
        public DateTime DatumKreiranja { get; set; }    // format: dd/MM/yyyy HH:mm

        
        public Rezervacija() { }

        
        public Rezervacija(int id, string putnikKorisnickoIme, int polazakId, StatusRezervacije status, DateTime datumKreiranja)
        {
            Id = id;
            PutnikKorisnickoIme = putnikKorisnickoIme;
            PolazakId = polazakId;
            Status = status;
            DatumKreiranja = datumKreiranja;
        }
    }
}