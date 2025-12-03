using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ritterturnier
{
    public class Schwert : Waffe
    {
        public Schwert(string bezeichnung) : base(bezeichnung)
        {
            Type = "S";
        }
    }
}
