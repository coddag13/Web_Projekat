using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models
{
    public class PolazakAutobusa
    {
        public int Id { get; set; }                         // jedinstven ID polaska
        public DateTime DatumVrijemePolaska { get; set; }     // format: dd/MM/yyyy HH:mm
        public DateTime OcekivaniDolazak { get; set; }      // format: dd/MM/yyyy HH:mm
        public string MjestoPolaska { get; set; }            // adresa mjesta polaska
        public string MjestoDolaska { get; set; }            // adresa mjesta dolaska
        public int BrojMjesta { get; set; }                  // ukupan broj sjedišta u autobusu
        public int SlobodnaMjesta { get; set; }              // trenutno raspoloživa mjesta

        
        public PolazakAutobusa() { }

        
        public PolazakAutobusa(int id, DateTime datumVrijemePolaska, DateTime ocekivaniDolazak,
                       string mjestoPolaska, string mjestoDolaska, int brojMjesta, int slobodnaMjesta)
        {
            Id = id;
            DatumVrijemePolaska = datumVrijemePolaska;
            OcekivaniDolazak = ocekivaniDolazak;
            MjestoPolaska = mjestoPolaska;
            MjestoDolaska = mjestoDolaska;
            BrojMjesta = brojMjesta;
            SlobodnaMjesta = slobodnaMjesta;
        }

    }
}