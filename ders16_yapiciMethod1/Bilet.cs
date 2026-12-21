using System;
using System.Collections.Generic;
using System.Text;

namespace ders16_yapiciMethod1
{
    internal class Bilet
    {
        public string Ad { get; set; }
        public string  Soyad { get; set; }
        public int KoltukNumarasi { get; set; }

        public Bilet()
        {
            Console.WriteLine("Bilet Oluşturuldu");
        }
        public Bilet(string _ad,string _soyad,int _koltuk)
        {
            Ad = _ad;
            Soyad = _soyad;
            KoltukNumarasi = _koltuk;
        }
        public Bilet(int koltukNumarasi)
        {
            KoltukNumarasi = koltukNumarasi;
        }

    }
}
