//öğrenciler için öğrencilerin ad, soyad, numara, ortalama bilgilerinin
//saklanabileceği bir sınıf geliştiriniz. öğrenci bilgilerini gösteren
//bir sınıf methodu yazınız. 2 adet öğrenci için sınıfınızı çağırıp kullanınız.
//Öğrencinin ortalamasına göre geçti/kaldı durumunu gösteren bir method yazınız.


using ders15_siniflar2;

Ogrenci ogr1 = new();
ogr1.ad = "Mustafa";
ogr1.soyad = "KURAL";
ogr1.numara = 25;
ogr1.ortalama = 48;

ogr1.BilgileriGoster();
ogr1.DurumGoster();