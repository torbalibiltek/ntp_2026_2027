/*Okuldaöğrenciler kantinden alışveri yapmak için akıllı kart kullanıyor.
 * Kart içiden öğrencinin adı, Soyadı, ve bakiye bilgileri saklanıyor.
 * öğrenci bakiye bilgisi 0 ile 500 arasında olabilsin.
 * Kart sınıfı içerisinde BakiyeYukle ve OdemeYap Methodları tanımlayınız.
 *  Kurallar:
 *  Bakiye yuklerken sadece pozitif değerler yüklenebilir.
 *  Odeme yaparken bakiyeden yuksek değerde ödeme yapılamaz yetersiz bakiye mesajı veriniz.
 *  ödeme tutarı 0 veya negatif ise hata versin.
 *  
 * 
 * 
 */
using ders16_kapsulleme2;

KantinKart kart = new();
kart.Ad = "Ali";
kart.Soyad = "Yasamaz";
kart.Bakiye = 500;

kart.BakiyeYukle(-100);
kart.BakiyeYukle(300);
kart.OdemeYap(1000);
kart.OdemeYap(250);

