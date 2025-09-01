using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models
{
    public class Sluzbenik
    {
        public string KorisnickoIme { get; set; }   // jedinstveno
        public string Sifra { get; set; }           
        public string Jmbg { get; set; }            //jedinstveno(13 numerickih karaktera)
        public string Ime { get; set; }             
        public string Prezime { get; set; }         
        public DateTime DatumRodjenja { get; set; } // format: dd/MM/yyyy
        public string Email { get; set; }           // jedinstven
        public bool Blokiran { get; set; }          

        
        public Sluzbenik()
        {
            Blokiran = false;
        }

        
        public Sluzbenik(string korisnickoIme, string sifra, string jmbg, string ime, string prezime,
                         DateTime datumRodjenja, string email, bool blokiran = false)
        {
            KorisnickoIme = korisnickoIme;
            Sifra = sifra;
            Jmbg = jmbg;
            Ime = ime;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
            Email = email;
            Blokiran = blokiran;
        }
    }
}