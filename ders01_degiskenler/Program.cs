//Tek satır açıklama

/*
Birden fazla satırda 
açıklama yapmak için
bu yöntem kullanılır
 */
Console.WriteLine("Hello, World!");
Console.Write("CSharp");
Console.WriteLine("Programlama");
Console.WriteLine("Öğreniyorum");
//Değişken tanımlama
//    degisken_tipi degisken_adi;
int sayi; //Bu bir değişken tanımlaması
sayi = 2028; //değişkenime değer atadım
Console.WriteLine(sayi);

int yas = 16; //değişken tanımlarken başlangıç değeri verebiliriz

Console.Write("Yaş:");
Console.WriteLine(yas);

yas = sayi; //Bir değişkeni başka bir değişkene atayabiliriz

Console.Write("Yeni Yaş:");
Console.WriteLine(yas);
/*
int ogrenciKimlikNumarasi;//camelCase
int OgretmenBransAdi;//PascalCase

//Macar Notasyonu
int iDeger;
float fOran;
iDeger = 20;
fOran = 1.8f;
*/
/*Bir öğrencinin;
 * Adı ve soyadı (string)
 * Numarası (string, int)
 * Bölümü (string)
 * Adresi (string)
 * Telefonu (string)
 * Bir dersten 1.sınav(int), 2.sınav(int) notlarını, 
 * genel ortalamasını(double) 46.7 gibi
 * Cinsiyet (char) --char tipinde tek tırnak 'E'
 * Devamsızlıkan Kalıp Kalmadığı (bool) true yada false
 * Bu değişkenleri tanımlayın, değer verin ve ekrana yazdırın
 * 
 */
string adSoyad = "Başar ACAROĞLU";
int okulNo = 1235; //string okulNo="1235";
string bolumu = "Bilişim Teknolojileri";
string adresi = "Torbalı";
string telefon = "0535234567";
int sinav1 = 60;
int sinav2 = 70;
float ortalama = 69.6f;
char cinsiyet = 'E';
bool devamsziliktanKaldi = false;
//...

Console.Write("Adı ve Soyadı:");
Console.WriteLine(adSoyad);
Console.Write("Okul Numarası:");
Console.WriteLine(okulNo);
Console.Write("Bölüm:");
Console.WriteLine(bolumu);
Console.Write("Adres:");
Console.WriteLine(adresi);
Console.Write("Telefon:");
Console.WriteLine(telefon);
Console.Write("1.Sınav Notu:");
Console.WriteLine(sinav1);
Console.Write("2.Sınav Notu:");
Console.WriteLine(sinav2);
Console.Write("Ortalaması:");
Console.WriteLine(ortalama);
Console.Write("Cinsiyet:");
Console.WriteLine(cinsiyet);
Console.Write("Devamsızlıktan kalma durumu:");
Console.WriteLine(devamsziliktanKaldi);

//...
//...
