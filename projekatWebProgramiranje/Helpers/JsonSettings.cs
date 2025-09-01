using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace projekatWebProgramiranje.Helpers
{
    public class JsonSettings
    {
        // Za modele sa samo datumom (Putnik, Sluzbenik, Administrator)
        public static JsonSerializerSettings DateOnlySettings()
        {
            var s = new JsonSerializerSettings();
            s.Converters.Add(new StrictDateTimeConverter("dd/MM/yyyy"));
            return s;
        }

        // Za modele sa datumom i vremenom (Polazak, Rezervacija)
        public static JsonSerializerSettings DateTimeSettings()
        {
            var s = new JsonSerializerSettings();
            // Ako koristiš enum StatusRezervacije kao string u JSON-u:
            s.Converters.Add(new StringEnumConverter());
            s.Converters.Add(new StrictDateTimeConverter("dd/MM/yyyy HH:mm", "dd/MM/yyyy"));
            return s;
        }
    }
}