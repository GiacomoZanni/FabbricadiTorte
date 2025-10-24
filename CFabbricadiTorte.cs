using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricadiTorte
{
    internal class CFabbricadiTorte
    {
        List<CTorta> FabbricadiTorte = new List<CTorta>();

        public void Inventario()
        {
            foreach (CTorta T in FabbricadiTorte)
            {
                Console.WriteLine($"{T}");
            }
        }

        public void Aggiungi(CTorta T)
        {
            FabbricadiTorte.Add(T);
        }
    }
}
