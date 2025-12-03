using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Teilnehmerliste
    {
        public List<Ritter> _teilnehmerliste = new List<Ritter>();

        public Teilnehmerliste() { }

        public void addTeilnehmer(Ritter _ritter)
        {
            foreach (Teilnehmer t in _teilnehmerliste)
            {
                if (t.Name == _ritter.Name)
                {
                    throw new NameSchonVorhandenException($"\nName bereits vorhanden: {_ritter.Name}\n");
                }
            }
            _teilnehmerliste.Add(_ritter);
        }

        public string listeAlleTeilnehmer()
        {
            string s = "";
            foreach (Teilnehmer t in _teilnehmerliste)
            {
                s += t.toString();
            }
            return s;
        }

        public List<Ritter> alleMitWaffenart(string _waffenart)
        {
            List<Ritter> _result = new List<Ritter>();
            foreach (Teilnehmer t in _teilnehmerliste)
            {
                if (t is Ritter _ritter && _ritter.getWaffenart() == _waffenart)
                {
                    _result.Add(_ritter);
                }
            }
            return _result;
        }
    }
}
