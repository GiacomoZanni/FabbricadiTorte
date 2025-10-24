using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricadiTorte
{
    abstract internal class CTorta
    {
        private double _peso;
        private double _raggio;

        public double peso
        {
            get { return _peso; }
            set { _peso = value; }
        }
        public double raggio
        {
            get { return _raggio; }
            set { _raggio = value; }
        }

        public CTorta(double Peso, double Raggio)
        {
            peso = Peso;
            raggio = Raggio;
        }
        
        public virtual void Descrizione()
        {
            Console.WriteLine($"La torta in questione ha un peso di {peso} kg ed è di raggio {raggio}");
        }
    }
}
