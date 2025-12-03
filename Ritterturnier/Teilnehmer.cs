using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Teilnehmer
    {
        private static int _temp = 1;

        [JsonInclude]
        public int ID { get; set; }

        [JsonInclude]
        public string Name { get; set; }

        [JsonInclude]
        public string Telefonnummer { get; set; }

        [JsonInclude]
        public string Rufname { get; set; }

        [JsonConstructor]
        public Teilnehmer(string name, string telefonnummer, string rufname)
        {
            ID = _temp++;
            Name = name;
            Telefonnummer = telefonnummer;
            Rufname = rufname;
        }

        public Teilnehmer() { }

        public virtual string toString()
        {
            string s = $"Nummer:\t{ID}\nName:\t\t{Name}\nRufname:\t{Rufname}\n";
            return s;
        }
    }
}
