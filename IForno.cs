using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricadiTorte
{
    internal interface IForno
    {
        public void Refrigera(int tempodicottura)
        {
            Console.WriteLine($"La tua torta deve cuocere in forno per {tempodicottura} minuti ");
        }
    }
}
