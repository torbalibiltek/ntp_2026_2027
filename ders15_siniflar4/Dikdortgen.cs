using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ders15_siniflar4
{
    internal class Dikdortgen
    {
        public int UzunKenar;
        public int KisaKenar;

        public int AlanHesapla()
        {
            return UzunKenar * KisaKenar;
        }
        public int Cevrehesapla()
        {
            return (UzunKenar + KisaKenar) * 2;
         
            
        }
        public bool KareMi()
        {
            if (UzunKenar == KisaKenar) //True, False
            {
                return true;

            }
            else
            {
                return false;
            }
        }
        public bool KareMi2()
        {
            return UzunKenar == KisaKenar;//True, False
        }

        public double KosegenHesapla()
        {
            double hesap = Math.Pow(UzunKenar, 2) + Math.Pow(KisaKenar, 2);
            return Math.Sqrt(hesap);
        }
    }

}
