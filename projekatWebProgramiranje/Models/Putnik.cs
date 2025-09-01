using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models
{
    public class Putnik
    {
        
            public string KorisnickoIme { get; set; }   // jedinstveno 
            public string Sifra { get; set; }            
            public string Jmbg { get; set; }            // jedinstveno(13 brojeva)
            public string Ime { get; set; }             
            public string Prezime { get; set; }         
            public DateTime DatumRodjenja { get; set; } // format: dd/MM/yyyy
            public string Email { get; set; }           
            public string BrojPasosa { get; set; }      
            public List<int> Rezervacije { get; set; } = new List<int>();

            
            public Putnik() {}

            
            public Putnik(string korisnickoIme, string sifra, string jmbg, string ime, string prezime,
                          DateTime datumRodjenja, string email, string brojPasosa)
            {
                KorisnickoIme = korisnickoIme;
                Sifra = sifra;
                Jmbg = jmbg;
                Ime = ime;
                Prezime = prezime;
                DatumRodjenja = datumRodjenja;
                Email = email;
                BrojPasosa = brojPasosa;
                Rezervacije = new List<int>();
            }
        
    }
}