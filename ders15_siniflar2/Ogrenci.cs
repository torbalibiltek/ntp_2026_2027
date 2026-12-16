using System;
using System.Collections.Generic;
using System.Text;

namespace ders15_siniflar2
{
    internal class Ogrenci
    {
        public int numara;
        public string ad;
        public string soyad;
        public double ortalama;

        public void BilgileriGoster()
        {
            Console.WriteLine($"Numara: {numara}" +
                $" Ad Soyad: {ad} {soyad}" +
                $" Ortalama: {ortalama}");
        }

        public void DurumGoster()
        {
            if(ortalama<50)
            {
                Console.WriteLine("KALDI");
            }
            else
            {
                Console.WriteLine("GEÇTİ");
            }
        }
    }
}
