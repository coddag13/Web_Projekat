using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Models.ViewModels
{
    public class SluzbenikRezervacijaVM
    {
        
            public int RezervacijaId { get; set; }
            public int PolazakId { get; set; }

            public string PutnikKorisnickoIme { get; set; }
            public string Jmbg { get; set; }
            public string Ime { get; set; }
            public string Prezime { get; set; }

            public StatusRezervacije Status { get; set; } // Aktivna/Otkazana
        
    }
}