using System;
using System.Runtime.CompilerServices;
using System.Xml;

namespace Väderstation
{
    class Program
    {
        static void Main()
        {

            Stad s1 = new();
            Stad s2 = new();
            Stad s3 = new();
            Stad s4 = new();
           

            Stad[] städer = [s1, s2, s3, s4];

            for (int i = 0; i < 4; i++)
            {
                städer[i].namn = LäsStad();
                städer[i].temp = LäsTempratur();
            }


            // int linsok(string[] städer, int n, int söktemp) {}

            static string LäsStad()
            {

                string namn;

                Console.WriteLine("Skriv in stad:");
                namn = Console.ReadLine();


                return namn;
            }

            static int LäsTempratur()
            {

                int tempratur;

                Console.WriteLine("Skriv in tempratur:");
                tempratur = Convert.ToInt32(Console.ReadLine());


                return tempratur;
            }


            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine(städer[i].ToString());
            }

        }
    }
}