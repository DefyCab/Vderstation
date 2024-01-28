using System;
namespace Väderstation
{
    class PunktTest
    {
        static void Main(string[] args)
        {
            // Stad stad1 = new Stad();
            // stad1.hämtaStadOchTempratur("Stockholm", 19);
            // Console.WriteLine(stad1.ToString());


            Stad stockholm = new();
            stockholm.hämtaStadOchTempratur("Stockholm", 20);
            Stad tallinn = new();
            tallinn.hämtaStadOchTempratur("Tallinn", 18);

            // int linsok(string[] städer, int n, int söktemp) {

                

            // }
            
            Console.WriteLine(stockholm.ToString());

        }
    }
}