using System;
using System.Collections.Generic;
using System.Text;

namespace ders16_kapsulleme_1
{
    internal class Ogrenci
    {
        private double ortalama; //field (Alan)-Verinin saklandığı yer

        public string Ad { get; set; }
        public string Soyad { get; set; }
        public int Numara { get; set; }
        public double Ortalama //property(Özellik)-Veriye erişmek için kapı
        {
            get //get metodu -Okuma
            {
                return ortalama;
            }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Ortalama için 0-100 arasında değer girin");
                }
                else {
                    ortalama = value;//Dışarıdan gelen değer-Yazma
                }
            }
        }

        public void BilgileriYazdir()
        {
            Console.WriteLine($"Ad: {Ad} Soyad: {Soyad} Numarası:{Numara} " +
                $"Ortalama:{ortalama}");
        }
    }
}
