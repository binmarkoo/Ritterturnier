using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Waffe
    {
        [JsonInclude]
        public string Bezeichnung { get; set; }

        [JsonInclude]
        public string Type { get; set; }

        public Waffe(string bezeichnung)
        {
            Bezeichnung = bezeichnung;
            Type = "W";
        }

        public virtual string getType()
        {
            return Type;
        }

        public string toString()
        {
            string s = $"Waffe:\nBezeichnung:\t{Bezeichnung}\nArt:\t\t{getType()}\n";
            return s;
        }
    }
}
