using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Lanze : Waffe
    {
        public Lanze(string bezeichnung) : base(bezeichnung)
        {
            Type = "L";
        }
    }
}
