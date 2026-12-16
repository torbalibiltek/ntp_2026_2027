/* Dikdortgen isimli bir sınıf yazınız. Dikdortgen sınıfı 
- kısa kenar ve uzun kenar olmak üzere iki adet sayısal değeri saklayabilmekte 
- ve alan hesapla, çevre hesapla, 
- kare mi olduğunu söyleyen ve köşegen uzunluğu metotlarını barındırmaktadır.
- Tüm metotlar geriye değer döndürmektedir.
- Bu sınıfı kullanacak kodları da hazırlayınız.
 */

using ders15_siniflar4;

Dikdortgen _dikdortgen = new();
_dikdortgen.KisaKenar = 10;
_dikdortgen.UzunKenar = 10;


Console.WriteLine($"Dikdörtgen'in Alanı = {_dikdortgen.AlanHesapla()}");
Console.WriteLine($"Dikdörtgen'in Çevresi = {_dikdortgen.Cevrehesapla()}");
Console.WriteLine($"Kare Mi? = {(_dikdortgen.KareMi()?"Evet":"Hayır")}");
if (_dikdortgen.KareMi())
    Console.WriteLine("Bu bir karedir");
else
    Console.WriteLine("Bu bir dikdörtgendir");
Console.WriteLine($"Köşegen Hesapla = {_dikdortgen.KosegenHesapla()}");