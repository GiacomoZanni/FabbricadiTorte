namespace FabbricadiTorte
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CTorta tiramisù = new CTiramisù(6, 100);
            CTorta sacher = new CSacher(2, 200);
            CFabbricadiTorte FabbricadiFrancesco = new CFabbricadiTorte();
            FabbricadiFrancesco.Aggiungi(tiramisù);
            FabbricadiFrancesco.Aggiungi(sacher);
            tiramisù.Descrizione();
            tiramisù.Refrigera(10);
        }
    }
}