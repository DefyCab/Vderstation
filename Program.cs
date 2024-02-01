using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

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

            // Skapade inmatadeStäder för att ha ett objekt som inte är sorterat.
            Stad i1 = new();
            Stad i2 = new();
            Stad i3 = new();
            Stad i4 = new();

            // Internationella städer

            // Stad LosAngelos = new();
            // Stad NewYork = new();


            // Jag lägger Stadobjektet in en array som heter "städer".
            Stad[] städer = [s1, s2, s3, s4];
            Stad[] inmatadeStäder = [i1, i2, i3, i4];
            // Stad[] internationellaVärden = new(2); 

            string[] räkneord = ["första", "andra", "tredje", "fjärde"];

            // I den här loopen anropas funktionerna LäsStad och LäsTempratur. De låter anvädaren först skriva in namnet på staden
            // och sen stadens tempratur. För att göra det användarvänligt skapade jag en räkneordsarray som anger vilken stad i ordningen
            // det är. Jag skickar sen med stadens namn till LäsTempratur metoden så att frågan anger staden när tempratur efterfrågas.

            int i = 0;
            while (i < 4)
            {
                int kontroll;
                städer[i].namn = LäsStad(räkneord[i]);
                städer[i].temp = LäsTemperatur(städer[i].namn);
                kontroll = städer[i].temp;
                inmatadeStäder[i].namn = städer[i].namn;
                inmatadeStäder[i].temp = städer[i].temp;

                // If-satsen kontrollerar att användaren matar in ett värde som ligger mellan ramarna. Loopen kommer
                // inte vidare innan dess då i inte räknas upp. Därför valde jag en while-loop.
                if (kontroll >= 60)
                {
                    Console.WriteLine("\nAnge ett värde mellan -60 C och 60 C. Försök igen!");
                    Console.WriteLine("Du måste ange namnet på staden igen samt korrekt temperatur.\n");
                }
                else if (kontroll <= -60)
                {
                    Console.WriteLine("\nAnge ett värde mellan -60 C och 60 C. Försök igen!");
                    Console.WriteLine("Du måste ange namnet på staden igen samt korrekt temperatur.\n");
                }
                else
                {
                    i++;
                }
            }

            Console.WriteLine("\nSkriv in den tempratur du vill söka efter: ");
            int söktemp = Convert.ToInt32(Console.ReadLine());
            int n = städer.Length;

            int resultat;

            resultat = LinjärSökning(städer, n, söktemp);

            // Om resultatet inte är likamed -1 så akiveras den första satsen.

            if (resultat != -1)
            {
                Console.WriteLine("\nDen tempratur du sökt återfanns i fältet \"Städer\" vid index " + resultat + ".");
            }
            else
            {
                Console.WriteLine("\nDen tempratur du sökt i fältet \"Städer\" återfanns ej.");
            }

            HuvudMeny();

            void HuvudMeny()
            {
                Console.WriteLine("\nVälkommen tillbaka till huvudmenyn:\n");

                Console.WriteLine("Huvudmeny:");
                Console.WriteLine("(1) Sök efter tempratur i dina inmatade städer.");
                Console.WriteLine("(2) Visa lista över dina inmatade städer.");
                Console.WriteLine("(3) Visa sorterad lista över inmatade städer med lägst tempratur.");
                Console.WriteLine("(4) Visa den stad med lägst tempratur.");
                Console.WriteLine("(5) Visa den stad med högst tempratur.");
                Console.WriteLine("(6) Gör en binär sökning efter en specifik tempratur.");
                Console.WriteLine("(7) Avsluta programmet");
                Console.WriteLine("Ditt val: ");

                string menyVal = Console.ReadLine();

                switch (menyVal)
                {
                    case "1":
                        {
                            Console.WriteLine("\nSkriv in den tempratur du vill söka efter: ");
                            söktemp = Convert.ToInt32(Console.ReadLine());
                            int sökResultat = LinjärSökning(städer, n, söktemp);
                            if (sökResultat != -1)
                            {
                                Console.WriteLine("\nDen tempratur du sökt återfanns i osorterade fältet \"Städer\" vid index " + sökResultat + ".");
                            }
                            else
                            {
                                Console.WriteLine("\nDen tempratur du sökt i fältet \"Städer\" återfanns ej.");
                            }
                            HuvudMeny();
                            break;
                        }

                    case "2":
                        {
                            Console.WriteLine();
                            for (int k = 0; k < n; k++)
                            {
                                Console.WriteLine(inmatadeStäder[k].ToString());
                            }
                            HuvudMeny();
                            break;
                        }
                    case "3":
                        {
                            BubbleSort(städer, n);
                            HuvudMeny();
                            break;
                        }
                    case "4":
                        {
                            LägstaTemperatur(städer);
                            HuvudMeny();
                            break;
                        }
                    case "5":
                        {
                            HögstaTemperatur(städer);
                            HuvudMeny();
                            break;
                        }

                    case "6":
                        {
                            // Jag ser till att sortera listan innan annars fungerar inte binär sökning.
                            BubbleSorteringUtanUtskrift(städer, n);
                            Console.WriteLine("\nSkriv in den tempratur du vill söka efter: ");
                            söktemp = Convert.ToInt32(Console.ReadLine());
                            int hög = n - 1;
                            int låg = 0;
                            int sökResultat = BinärSökning(städer, söktemp, låg, hög);
                            if (sökResultat != -1)
                            {
                                Console.WriteLine("\nDen tempratur du sökt återfanns i sorterade fältet \"Städer\" vid index " + sökResultat + ".");
                                Console.WriteLine("Staden var \"" + städer[sökResultat].namn + "\" och temperaturen: " + städer[sökResultat].temp + " grader.");
                            }
                            else
                            {
                                Console.WriteLine("\nDen tempratur du sökt i fältet \"Städer\" återfanns ej.");
                            }
                            HuvudMeny();
                            break;
                        }

                    case "7":
                        {
                            Console.WriteLine("\nTack för att du använde sorteringsappen!");
                            System.Environment.Exit(0);
                            break;
                        }

                    default:
                        {
                            Console.WriteLine("\nFelaktigt val.");
                            HuvudMeny();
                            break;
                        }
                }
            }

            Console.WriteLine("\nTack för att du använde sorteringsappen!");

            // Jag har kommenterat ut låga Console.Writeline som hjälpte mig att få kläm på vad som hände varje runda. Det är
            // komplicerat räkna ut i huvudet eller ens med papper och penna teoretiskt innan man konkret testar.
            // Fuktionen går igenom arrayen städer och flyttar objekt med lägre tempratur till en tidigare position.
            // Det borde gå att göra ett enklare sätt där man använder objektet utan att anropa dess attrubut men jag
            // lyckades inte med någon bättre lösning. Det blev en del kodrepitition som aldrig är önskvärd.

            static void BubbleSort(Stad[] städer, int n)
            {

                for (int i = 0; i < n - 1; i++)
                {
                    // Console.WriteLine(i);
                    for (int j = 0; j < n - 1 - i; j++)
                    {
                        // Console.WriteLine(j);
                        if (städer[j + 1].temp < städer[j].temp)
                        {
                            int temporärTemp = städer[j + 1].temp;
                            string temporärtNamn = städer[j + 1].namn;
                            städer[j + 1].temp = städer[j].temp;
                            städer[j + 1].namn = städer[j].namn;
                            städer[j].temp = temporärTemp;
                            städer[j].namn = temporärtNamn;

                        }
                        // else
                        // {
                        //     Console.WriteLine("else" + j);
                        //}
                    }
                }

                Console.WriteLine("\nLista där staden med den lägsta tempraturen står först\n: ");

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine(städer[i].ToString());
                }
            }

            // Den här metoden sorterar listan innan binär sökning anropas.

            static void BubbleSorteringUtanUtskrift(Stad[] städer, int n)
            {

                for (int i = 0; i < n - 1; i++)
                {

                    for (int j = 0; j < n - 1 - i; j++)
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
            }

            static int LinjärSökning(Stad[] städer, int n, int söktemp)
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
                string? namn;

                Console.WriteLine("Skriv in namnet på " + räkneord + " staden:");
                namn = Console.ReadLine();

                return namn;
            }

            // Metoden tar in ett argument "stad" för att kunna skriva ut vilken stad tempraturangivelsen gäller. Metoden returnerar tempratur som lagras
            // i "städer" arrayen under motsvarande Stadsobjekt.

            static int LäsTemperatur(string stad)
            {
                int temperatur;

                Console.WriteLine("Skriv in tempratur för " + stad + ":");
                temperatur = Convert.ToInt32(Console.ReadLine());

                return temperatur;
            }

            void LägstaTemperatur(Stad[] städer)

            {
                BubbleSorteringUtanUtskrift(städer, n);

                Console.WriteLine("\nStaden med lägst tempratur är " + städer[0].namn + " med " + städer[0].temp + " grader.");
            }

            void HögstaTemperatur(Stad[] städer)

            {
                BubbleSorteringUtanUtskrift(städer, n);

                Console.WriteLine("\nStaden med högst tempratur är " + städer[3].namn + " med " + städer[3].temp + " grader.");
            }

            static int BinärSökning(Stad[] städer, int söktemp, int låg, int hög)
            {

                // Om det lägsta indexpositionen "låg" är större än den högsta indexpositionen "hög" så finns inte det sökta
                // värdet. Eftersom metoden anropar sig själv om och om igen kommer denna if-sats bli sann om det sökta värdet ej hittats.

                if (låg > hög)
                {
                    return -1;
                }
                else
                {
                    int mitt = (låg + hög) / 2;
                    if (söktemp == städer[mitt].temp)
                    {
                        return mitt;
                    }
                    else if (söktemp < städer[mitt].temp)
                    {
                        // Om det visar sig att den sökta temperaturen ligger under mittvärdet så 
                        // anropas funktionen igen fast med n (längden på arrayen) reducerad med -1.
                        // På så sätt kan anropas metoden igen men nu med nytt högsta värde.
                        return BinärSökning(städer, söktemp, låg, mitt - 1);
                    }
                    else
                    {
                        return BinärSökning(städer, söktemp, mitt + 1, hög);
                    }
                }
            }
        }
    }
}