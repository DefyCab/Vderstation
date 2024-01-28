using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using System.Xml.XPath;

namespace Väderstation
{
    class Program
    {
        static void Main()
        {
            // Här skapar jag fyra tomma Stadsobjekt. Staden namn och tempratur låter jag användaren fylla i senare.
            Stad s1 = new();
            Stad s2 = new();
            Stad s3 = new();
            Stad s4 = new();

            // Jag lägger Stadobjektet in en array som heter "städer".
            Stad[] städer = [s1, s2, s3, s4];
            string[] räkneord = ["första", "andra", "tredje", "fjärde"];

            // I den här loopen anropas funktionerna LäsStad och LäsTempratur. De låter anvädaren först skriva in namnet på staden
            // och sen stadens tempratur. För att göra det användarvänligt skapade jag en räkneordsarray som anger vilken stad i ordningen
            // det är. Jag skicar sen med stadens namn till LäsTempratur metoden så att frågan anger staden när tempratur efterfrågas.

            for (int i = 0; i < 4; i++)
            {
                städer[i].namn = LäsStad(räkneord[i]);
                städer[i].temp = LäsTempratur(städer[i].namn);
            }

            Console.WriteLine("Skriv in den tempratur du vill leta efter: ");
            int söktemp = Convert.ToInt32(Console.ReadLine());
            int n = städer.Length;

            int result;


            // for(int i = 0; i < n; i++)
            // {
            result = linsok(städer, n, söktemp);


            // Om resultatet inte är likamed -1 så akiveras den första satsen.

            if (result != -1)
            {
                Console.WriteLine("\nDen tempratur du sökt återfanns i fältet \"Städer\" vid index " + result);
            }
            else
            {
                Console.WriteLine("\nDen tempratur du sökt i fältet \"Städer\" återfanns ej");
            }

            bubblesort(städer, n);

           
 
            static void bubblesort(Stad[] städer, int n)
            {

 
            // Första rundan:
            // i = 0 <= (4 - 2) 

            // j = 0 <= 4 - 2 - 0 = 2

            // if (2 + 1) < (2)

            // Andra rundan:
            // i = 1 <= (4 - 2) 

            //j = 1 <= (4 - 2 - 1) = 1

            // Tredje rundan 
            // i = 2 <= (4 - 2)

            // j = 2 <= (4 - 2 - 2) = 2

            // Fjärde rundan
            // i = 3 <= 4 - 2

            // j = 3 <= (4-2-3)


            for (int i = 0; i <= n - 2; i++)
            {
                for (int j = 0; j <= n - 2 - i; j++)
                {
                    if (städer[j + 1].temp < städer[j].temp)
                    {
                        int temporärTemp = städer[j + 1].temp;
                        string temporärtNamn = städer[j + 1].namn;
                        städer[j + 1].temp = städer[j].temp;
                        städer[j + 1].namn = städer[j].namn;
                        städer[j].temp = temporärTemp;
                        städer[j].namn = temporärtNamn;

                    }
                }
            }
 
            Console.WriteLine("Lista där staden med den lägsta tempraturen står först: ");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(städer[i].ToString());
            }
            }

            // static void bubblesort(Stad[] städer, int n)
            // {

            //     for (int i = 0; i <= n - 1; i++)
            //     {
            //         for (int j = 0; j < n - i - 1; j++)
            //         {
            //             if (städer[j].temp < städer[j + 1].temp)
            //             {
            //                 städer[i].temp = städer[i - 1].temp;
            //             }
                        
            //         }

            //         Console.WriteLine(städer[i].ToString());
            //     }
            // }

            
            // static void bubblesort(Stad[] städer, int n)
            // {

            //     for (int i = 0; i < n -1; i++)
                
            //     {
            //         if (städer[i].temp > städer[i + 1].temp)
            //             {
            //                 int tillfällig = 0;
            //                 städer[i].temp = tillfällig;
            //                 städer[i + 1].temp = städer[i].temp;
            //                 städer[i + 1].temp = tillfällig;
            //             // } else {
            //             //     break;
            //             }
                        
                
            //      Console.WriteLine(städer[i].ToString());
            //     }
            // }




                // for (int j = 0; j < n; j++)
                // {
                //     Console.WriteLine(städer[j].ToString());
                // }


            

            static int linsok(Stad[] städer, int n, int söktemp)
            {

                // Om två städer har samma tempratur kommer den returnera den första stadens index. Det är en brist men i uppgiften
                // verkade det som att alla tempratur kan antas vara olika. Om jag hinner ska jag försöka hitta en lösning.
                // Index är 5 som default. Jag satte den inte till noll för då vet man om den returnerar "5" ser man problemet, 
                // men 0 kan det verka som allt är okej. Eftersom index sätts till "i" så spelar den initiala värdet ingen roll om
                // allt fungerar.

                int index = 5;
                int i = 0;
                while (i < n)

                {
                    if (städer[i].temp == söktemp)
                    {
                        index = i;
                        break;
                    }
                    else
                    {
                        index = -1;
                    }
                    i++;
                }

                return index;
            }

            // Funktionen "LäsStad" ber användaren skriva stadens namn. Detta namn returnas sedan och lagras i arrayn "städer" på plats 0-3(4 platser).

            static string LäsStad(string räkneord)
            {
                string namn;

                Console.WriteLine("Skriv in namnet på " + räkneord + " staden:");
                namn = Console.ReadLine();

                return namn;
            }

            // Metoden tar in ett argument "stad" för att kunna skriva ut vilken stad tempraturangivelsen gäller. Metoden returnerar tempratur som lagras
            // i "städer" arrayen under motsvarande Stadsobjekt.

            static int LäsTempratur(string stad)
            {

                int tempratur;

                Console.WriteLine("Skriv in tempratur för " + stad + ":");
                tempratur = Convert.ToInt32(Console.ReadLine());

                return tempratur;
            }

            // for (int i = 0; i < 4; i++)
            // {
            //     Console.WriteLine(städer[i].ToString());
            // }

        }
    }
}