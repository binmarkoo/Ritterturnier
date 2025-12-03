using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Ritterturnier
{
    public class Keule : Waffe
    {
        public Keule(string bezeichnung) : base(bezeichnung)
        {
            Type = "K";
        }
    }
}
