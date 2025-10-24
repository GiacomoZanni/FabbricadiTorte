using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FabbricadiTorte
{
    internal class CTiramisù : CTorta , IFrigo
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

        public CTiramisù(double Peso, double Raggio) : base(Peso, Raggio)
        {
            peso = Peso;
            raggio = Raggio;
        }

        public override void Descrizione()
        {
            Console.WriteLine($"Sono un tiramisù con un peso di {peso} kg ed il raggio di {raggio} cm");
        }
    }
}
