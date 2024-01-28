using System;

namespace Väderstation
{
    public class Stad
    {
        public string? namn;
        public int temp; 
        public string ToString() 
        {
            return "Stad: " + namn + " Tempratur: " + temp;
        }
    }
}