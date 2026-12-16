/* Hesap isimli bir sınıf yazınız. Hesap sınıfı 
 * iki adet sayıyı saklayabilmekte 
 * ve toplama, çıkarma, çarpma, bölme, 
 * karşılaştır, enbüyük ve en küçük methodlarını 
 * barındırmaktadır.
 * Tüm methodlar geriye değer döndürmektedir.
 * Bu sınıfı kullanacak kodlarıda hazırlayınız.
 */

using ders15_sinniflar3;

Hesap hesap = new();

hesap.sayi1 = 5;
hesap.sayi2 = 5;

Console.WriteLine($"Toplam: {hesap.Topla()}");
Console.WriteLine($"Fark: {hesap.Cikar()}");
Console.WriteLine($"Çarpım: {hesap.Carpma()}");
Console.WriteLine($"Bölme: {hesap.Bolme()}");
Console.WriteLine($"En Büyük: {hesap.Buyuk()}");
Console.WriteLine($"En Küçük: {hesap.Kucuk()}");
Console.WriteLine($"Karşılaştırma: {hesap.Karsilastirma()}");


