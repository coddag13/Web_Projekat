using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models.ViewModels
{
    public class PrikazRezervacije
    {
        public int ID { get; set; }
        public StatusRezervacije Status { get; set; }
        public DateTime DatumKreiranja { get; set; }

        public int PolazakId { get; set; }
        public string MjestoPolaska { get; set; }
        public string MjestoDolaska { get; set; }
        public DateTime DatumVrijemePolaska { get; set; }
        public DateTime OcekivaniDolazak { get; set; }
    }
}