void selamVer() //Metodun başlığı (geriye dönüş tipi, metot adı ve parametreleri)
{
     Console.WriteLine($"Selam");//Metodun gövdesi (metodun yapacağı işlemler)
}
void adIleSelamVer(string ad) //Metodun başlığı (geriye dönüş tipi, metot adı ve parametreleri)
{
    Console.WriteLine($"Selam {ad}");//Metodun gövdesi (metodun yapacağı işlemler)
}
void adSoyadIleSelamVer(string ad, string soyad) //Metodun başlığı (geriye dönüş tipi, metot adı ve parametreleri)
{
    Console.WriteLine($"Selam {ad} {soyad}!");//Metodun gövdesi (metodun yapacağı işlemler)
}
selamVer(); //Metodu çağırma (metodun adı ve parametreleri)
adIleSelamVer("Ali"); //Metodu çağırma (metodun adı ve parametreleri")
adSoyadIleSelamVer("Başar", "Acaroğlu");
void toplamaYap(int sayi1,int sayi2)
{
    int toplam = sayi1 + sayi2;
    Console.WriteLine($"{sayi1} + {sayi2} = {toplam}");
}
toplamaYap(4, 5);
//paramatere değeri olarak isim ve adet bilgisi girilen methodn
//adet kadar isim yazmasını sağlayınız
//kereYazdir("Ali", 5);
//Çıktı:
//Ali
//Ali
//Ali
//Ali
//Ali
void kereYazdir(string isim, int adet)
{
    for( int i = 0; i < adet; i++)
    {
        Console.WriteLine(isim);
    }
}

kereYazdir("Mustafa", 6);
kereYazdir("Başar", 3);
kereYazdir("Abdi", 4);
//parametre olarak sembol ve adet bilgisi girilen methodun
//istenen adet kadar sembolü yan yana yazmasını sağlayınız
//cizgiCiz("*", 5);
//Çıktı:*****
void cizgiCiz(string sembol, int adet)
{
    for (int i = 0; i < adet; i++)
    {
        Console.Write(sembol);
    }
}
cizgiCiz("*", 5);
//Kullanıcıdan ürün adı, fiyat bigisi ve indirim oranı bilgilerini
//alıp indirimli fiyatı hesaplayıp ekrana yazdıran methodu yazınız

//indirimHesapla("Bilgisayar", 100, 30);
//Çıktı: indirmli bilgisayar fiyatı: 70 tl dir
//indirimliFiyat  = fiyat - (fiyat * indirim / 100)
void indirimHesapla(string urun,double fiyat,double oran)
{
    double indirim = fiyat / 100 * oran;
    Console.WriteLine($"indirimli {urun} fiyatı= {fiyat - indirim}");
}
indirimHesapla("Ütü", 1000, 35);
indirimHesapla("Kahve Makinesi", 4500, 10);
Console.Write("Ürün adı gir ");
string ad = Console.ReadLine();
Console.Write("Ürün fiyatını gir ");
double fiyat =double.Parse( Console.ReadLine());
Console.Write("indirim oranı gir ");
double oran = double.Parse(Console.ReadLine());
indirimHesapla(ad, fiyat, oran);




int toplamYap(int a,int b)
{
    return a + b;//Geriye değer döndürmek için return anahtar
                 //kelimesi kullanılır
}

int toplam=toplamYap(5, 6);
//Geriye Dönüş Yok + Paramettre Yok ---> void selamla()
//Geriye Dönüş yok + Parametre Vaer ---> void adIleSelamla(string ad)
//Geri Değer Dönüş Var + Parametre Var --> int toplamYap(int a,int b)
//Geri Değer Dönüş Var + Parametre Yok --> int SayiOku()





























