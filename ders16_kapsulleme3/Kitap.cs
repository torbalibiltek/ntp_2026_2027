using System;
using System.Collections.Generic;
using System.Text;

namespace ders16_kapsulleme3
{
    internal class Kitap
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public int SayfaAdedi { get; set; }
        public int RafNo { get; set; }
        public string DolapNo { get; set; }

        public string BulunduguYer //Calculated Property (Hesaplanmış Özellik)
        {
            get
            {
                return DolapNo + " - " + RafNo;
            }
        }

        private bool oduncDurumu = false;
        public bool OduncDurumu
        {
            get
            {
                return oduncDurumu;
            }
        }
        public void OduncAl()
        {
            if (oduncDurumu)
            {
                Console.WriteLine("Kitap zaten ödünç verilmiş");
            }
            else
            {
                oduncDurumu = true;
                Console.WriteLine("Kitap ödünç verilmiştir.");
            }
        }
        public void IadeEt()
        {
            if (oduncDurumu)
            {
                oduncDurumu = false;
                Console.WriteLine("Kitap iade ilemi gerçekleşti");
            }else Console.WriteLine("Kitap zaten ödünç verilmemiş.");

        }
    }
}
