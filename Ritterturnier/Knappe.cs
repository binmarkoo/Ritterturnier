using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Knappe
    {
        [JsonInclude]
        public string Name { get; set; }

        [JsonInclude]
        public string Telefonnummer { get; set; }

        [JsonInclude]
        public int Ausbildungsgrad { get; set; }

        [JsonConstructor]
        public Knappe(string name, string telefonnummer, int ausbildungsgrad)
        {
            Name = name;
            Telefonnummer = telefonnummer;
            Ausbildungsgrad = ausbildungsgrad;
        }

        public Knappe() { }

        public string toString()
        {
            string s = $"\nKnappe:\nName:\t\t{Name}\nAusbildungsgr.:\t{Ausbildungsgrad}\n\n";
            return s;
        }
    }
}
