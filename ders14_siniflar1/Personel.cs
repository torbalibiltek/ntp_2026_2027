using System;
using System.Collections.Generic;
using System.Text;

namespace ders14_siniflar1
{
    internal class Personel
    {
        public string ad;
        public string soyad;
        public int yas;
        public int calistigiYil;
        public double maas;

       public void personelBilgileriGoster()
        {
            Console.WriteLine($"Personel1 Bilgileri: " +
            $"{ad} {soyad} Maaş: {maas}"+
            $"Çalıştığı Yıl: {calistigiYil} Yaş : {yas}");

        }
        //ZamYap(zamOrani) metodunu tasarla ve kullan 
        public void ZamYap(double zamOrani)
        {
            double zam = maas / 100 * zamOrani;
            maas += zam;
        }
    }

}
 