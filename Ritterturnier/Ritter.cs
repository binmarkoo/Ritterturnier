using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Ritter : Teilnehmer
    {
        [JsonInclude]
        public Knappe Knappe { get; set; }

        [JsonInclude]
        public Waffe Waffe { get; set; }

        [JsonConstructor]
        public Ritter(string name, string telefonnummer, string rufname) : base(name, telefonnummer, rufname)
        {
            Knappe = null;
            Waffe = null;
        }

        public Ritter() { }

        public void addKnappe(Knappe knappe)
        {
            Knappe = knappe;
        }

        public void addWaffe(Waffe waffe)
        {
            Waffe = waffe;
        }

        public string getWaffenart()
        {
            return Waffe.getType();
        }

        public override string toString()
        {
            string s = base.toString() + "\n";

            if (Waffe != null) 
            {
                s += Waffe.toString();
            }

            if (Knappe != null)
            {
                s += Knappe.toString();
            }
            return s;
        }

        public string toJson()
        {
            string json = JsonSerializer.Serialize(new
            {
                ID,
                Name,
                Telefonnummer,
                Rufname,
                Waffe,
                Knappe,
            });
            return json;
        }
    }
}
