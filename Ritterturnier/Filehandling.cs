using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Filehandling
    {
        private string _path = "../../../save.json";
        
        public Filehandling() { }

        public void writeToFile(Teilnehmerliste teilnehmerliste)
        {
            string json = "";
            int count = 0;

            foreach (Teilnehmer t in teilnehmerliste._teilnehmerliste)
            {
                count++;
                json += ((Ritter)t).toJson();

                if (count < teilnehmerliste._teilnehmerliste.Count)
                {
                    json += ",\n";
                }
            }
            File.WriteAllText(_path, $"[{json}]");
        }

        public Teilnehmerliste readFromFile()
        {
            if(File.Exists(_path))
            {
                Teilnehmerliste t = new Teilnehmerliste();
                string json = File.ReadAllText(_path);
                t._teilnehmerliste = JsonSerializer.Deserialize<List<Ritter>>(json);

                return t;
            }

            return null;
        }
    }
}
