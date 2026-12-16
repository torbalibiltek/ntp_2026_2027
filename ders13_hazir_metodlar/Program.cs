//Hazır Kütüphane Metotları
//int.Parse, Console.Write, Console.ReadLine v.b
//Math, String, DateTime, Array metodları

//1.Matematik Metotları
/*
double sonuc = Math.Pow(2, 5);
Console.WriteLine($"2 üzeri 5 = {sonuc}");

int min = Math.Min(6, 9);
int maks = Math.Max(6, 9);

Console.WriteLine($"Küçük sayı = {min}, Büyük sayı={maks}");

int a = 8, b = 5, c = 3;
//int enKucuk = Math.Min(a, b);
//int enEnKucuk = Math.Min(enKucuk, c);
int enKucuk = Math.Min(a, Math.Min(b, c));

//Max - Maksimum, Min - Minimum, Sign - İşaretini Öğren 
//Abs - Mutlak, Pow - Üs Alma, Sqrt - Karekök
//Ceiling - Yukarı Yuvarlama,   Floor - Tabana Yuvarlama
//Round - En yakına Yuvarlama


int a = 1, b = 5, c = 6;

double d = b * b - 4 * a * c;

if(d>0)
{
    double k1 = (-b + Math.Sqrt(d)) / 2 * a;
    double k2 = (-b - Math.Sqrt(d)) / 2 * a;
    Console.Write($"k1={k1}, k2={k2}");
}
else if(d==0)
{
    double k1 = -b / 2 * a;
    Console.Write($"k1={k1}");
}
else
{
    Console.Write("Kçkler yok");
}
*/
/*
 string işleme methodları
Biçimlendirme ve temizleme methodları
 */
/*
string ad = " İsmail KÜÇÜK ";
string bosluksuzAd=ad.Trim();//başta ve sondaki boşlukları temizle
string buyukAd = ad.ToUpper();//Tüm harfler büyük
string kucukAd = buyukAd.ToLower();//Tüm harfler küçük
Console.WriteLine(ad);
Console.WriteLine(buyukAd);
Console.WriteLine(kucukAd);
//Arama ve Kontrol Methodları
string metin = "Merhaba Dünya nasılsın.";
var varMi = metin.Contains("aba");//aranan metin parçasını string içinde arar
var basliyorMu = metin.StartsWith("Merhaba");//aranan değer stringin başında var mı
var index = metin.IndexOf("aba");//aranan ifadenin konumunu döndürür
//Parçalama Birleştirme ve Değiştirme Methodları 
var parcala = metin.Substring(4);//metnin içinden parça alır.
var parcala2 = metin.Substring(4,3);//metnin içinden parça alır.
var parcala3 = metin.Substring(4,1);//metnin içinden parça alır.
var ayir = metin.Split("a");//verilen ifadeye göre stringi böler.
var uzunluk = metin.Length;//string uzunluğunu verir.
var degistir = metin.Replace("Merhaba", "Elveda");//Verilen ifadeyi yenisi ile değiştirir.
//Console.Write(degistir);
// Tarih saat methodları 
var tarih = DateTime.Now;//saat bilgisiyle tarih döndürür
Console.WriteLine(tarih);
var tarih2 = DateTime.Today;//saat bilgisi olmadan tarih döndürür
// .Day, .Month, .Year, .Hour, .Minute, .Second
 
Console.WriteLine(tarih2.AddDays(45));//tarihe 45 gün ekler 
// .AddDays, .AddMonths, .AddYears, .AddHours, .AddMinutes, .AddSeconds
 

Console.WriteLine("Short Date:" + tarih.ToShortDateString());
Console.WriteLine("Long Date:" + tarih.ToLongDateString());
Console.WriteLine("Short Time:" + tarih.ToShortTimeString());
Console.WriteLine("Long Time:" + tarih.ToLongTimeString());
//Parse ve Tarih te geçen zaman
DateTime dogumTarihi = DateTime.Parse("25.01.1981");
DateTime simdi = DateTime.Now;
var gecenZaman = simdi - dogumTarihi;
Console.WriteLine($"Doğduğunuzdan şimdiye" +
    $" kadar geçen " +
    $"zaman: {gecenZaman.TotalDays/365} yıl {gecenZaman.TotalDays % 365} gün");
*/

//Soru: Okulun bitiş zamanına kalan zamanı dakika olarak yazdırın

var bitisSaati = DateTime.Parse("17:20");
int i = 0;
while (true)
{
    i++;
    if (i > 15) i = 0;

    var aktifTarih = DateTime.Now;

    Console.ForegroundColor = (ConsoleColor) i ;
    Console.BackgroundColor = (ConsoleColor)15 - i;
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"                                                        ");
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"Okulun Bitmesine Kalan Zaman : {bitisSaati - aktifTarih}");
    Thread.Sleep(100);//delay(1000)
}











































