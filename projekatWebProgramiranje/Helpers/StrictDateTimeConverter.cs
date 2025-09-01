using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using Newtonsoft.Json;

namespace projekatWebProgramiranje.Helpers
{
    
   

    
        /// <summary>
        /// Striktno parsira datume prema zadatim formatima (npr. "dd/MM/yyyy", "dd/MM/yyyy HH:mm").
        /// Serijalizuje u prvi zadati format.
        /// </summary>
        public class StrictDateTimeConverter : JsonConverter<DateTime>
        {
            private readonly string[] _formats;

            public StrictDateTimeConverter(params string[] formats)
            {
                _formats = (formats == null || formats.Length == 0)
                    ? new[] { "dd/MM/yyyy" }
                    : formats;
            }

            public override DateTime ReadJson(JsonReader reader, Type objectType, DateTime existingValue,
                bool hasExistingValue, JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.String)
                {
                    var s = (string)reader.Value;
                    if (DateTime.TryParseExact(s, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        return dt;

                    throw new JsonSerializationException(
                        $"Neispravan format datuma: '{s}'. Očekivani formati: {string.Join(", ", _formats)}");
                }

                if (reader.TokenType == JsonToken.Date && reader.Value is DateTime dtv)
                    return dtv;

                throw new JsonSerializationException($"Neočekivan token {reader.TokenType} pri parsiranju datuma.");
            }

            public override void WriteJson(JsonWriter writer, DateTime value, JsonSerializer serializer)
            {
                writer.WriteValue(value.ToString(_formats[0], CultureInfo.InvariantCulture));
            }
        }
    }