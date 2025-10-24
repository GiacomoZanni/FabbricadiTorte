using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricadiTorte
{
    internal interface IFrigo
    {
        public void Refrigera(int tempodiraffreddamento)
        {
            Console.WriteLine($"La tua torta deve stare in frigo per {tempodiraffreddamento} minuti ");
        }
    }
}
