using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ders15_sinniflar3
{
    internal class Hesap
    {
        public double sayi1;
        public double sayi2;
        public double Topla()
        {
            return sayi1 + sayi2;
        }
        public double Cikar()
        {
            return sayi1 - sayi2;
        }
        public double Carpma()
        {
            return sayi1 * sayi2;
        }
        public double Bolme()
        {
            return sayi1 / sayi2;
        }
        public string Karsilastirma()
        {
            if (sayi1 > sayi2)

                return $"{sayi1} {sayi2}'den Daha Büyüktür.";
            else if (sayi2 > sayi1)
                return $"{sayi2}  {sayi1}'den Daha Büyüktür.";
            else
            {
                return $"{sayi1} {sayi2}'ye eşittir.";
            }
        }
        public double Buyuk()
        {
            double EnBuyuk = Math.MaxMagnitude(sayi1, sayi2);
            return EnBuyuk;
        }  
        public double Kucuk()
        {
            if (sayi2 > sayi1)
            {
                return sayi1;
            }
        else
            {
                return sayi2;
            }
        }
    }
}
