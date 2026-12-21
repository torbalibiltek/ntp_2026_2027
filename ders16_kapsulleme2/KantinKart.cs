using System;
using System.Collections.Generic;
using System.Text;

namespace ders16_kapsulleme2
{
    internal class KantinKart
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        private double bakiye;
        public double Bakiye
        {
            get { return bakiye; }
            set { if (value > 500 || value < 0)
                {
                    Console.WriteLine("Hatalı giriş");
                }
                else bakiye = value;
            }

        }

        public void BakiyeYukle(double miktar)
        {
            if(miktar<0)
            {
                Console.WriteLine("Negatif bakiye yüklenemez");
            }
            else
            {
                bakiye += miktar;
                Console.WriteLine($"{miktar} TL bakiye yüklendi. Bakiye: {bakiye}");
            }
        }

        public void OdemeYap(double miktar)
        {
            if(miktar<0)
            {
                Console.WriteLine("Ödeme miktarı negatif olamaz.");
            }
            else if(miktar>bakiye)
            {
                Console.WriteLine("Yetersiz bakiye");
            }
            else
            {
                bakiye -= miktar;
                Console.WriteLine($"{miktar} TL ödeme yapıldı. Bakiye: {bakiye}");

            }

        }
    }
}
