using System;

namespace Väderstation
{
    class Stad
    {
        private string? namn;
        private int temp; 
        public void hämtaStadOchTempratur(string stad, int tempratur) 
        {
            namn = stad;
            temp = tempratur;
        }
        public string ToString() 
        {
            return "Stad: " + namn + "\nTempratur:  " + temp;
        }
    }
}