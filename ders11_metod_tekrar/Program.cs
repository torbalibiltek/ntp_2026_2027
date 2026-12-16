goto dizitopla;
//parametresi yok, dönüş değeri yok
Console.Clear();//bir iş yapıyor, method/yöntem
//geriye dönüş yok, parametresi var
Console.WriteLine("Merhaba Dünya!");
//geriye dönüş var, parametresi var
int a = int.Parse("5");//5

void Selamla() //tanımlama
{
    Console.WriteLine("Merhaba....");
}
void AdIleSelamla(string ad)
{
    Console.WriteLine($"Merhaba {ad}");
}
Selamla();
AdIleSelamla("Ali");
void AdSoyadIleSelamla(string ad,string soyad)
{
    Console.WriteLine($"Merhaba {ad} {soyad}");
}
int SayiTopla(int a,int b)
{
    int toplam = a + b;
    return toplam;
}
Console.WriteLine(SayiTopla(3, 5));
int toplam = SayiTopla(4, 7);
//kullanıcıdan mevcut yıl ve doğum yılı bilgisi alarak
//yaş hesabı yapan bir method yazınız.
int YasHesapla(int yil, int dYil)
{
    int yas = yil - dYil;
    return yas;
}
int yas = YasHesapla(2026, 1980);
//Parametre olarak girilen değere kadar 1 den başlayarak
//sayıları toplayan bir method yazınız.
int SayimTopla(int x)
{
    int toplam = 0;
    for (int i = 1; i <= x; i++)
    {
        toplam =toplam+ i;
    }
    return toplam;
}
int sonuc = SayimTopla(10);
Console.WriteLine(sonuc);
//Parametre olarak 2 kenar uzunluğu girilen dik üçgenin
//alanını hesaplayan bir method geliştiriniz.
int AlanHesapla(int x, int y)
{
    int alan = x*y/2;
    return alan;
}
int alan = AlanHesapla(3, 5);
//parametre olarak girilen bir string dizide aranan değer
//var mı bulan method geliştiriniz.

//["ali","ayşe","fatma","hayriye"]
//aranan="yusuf"

string[] dizi = { "ali", "ayşe", "fatma", "hayriye" };
string aranan = "yusuf";
bool dizideVarmi(string[] dizi,string aranan)
{
    bool var = false;
    for (int i = 0; i < dizi.Length; i++)//dizini boyu kadar dön
    {
        if (dizi[i] == aranan)
        {
            var = true;
            break;
        }
    }
    return var;
}
if (dizideVarmi(dizi, aranan))
{
    Console.WriteLine($"{aranan} dizide var");
}
else
{
    Console.WriteLine($"{aranan} dizide yok");
}
//bool varMi=dizideBul(dizi,aranan);

dizitopla:
//Soru: Parametre olarak gönderilen tamsayı dizisinin
//içindeki sayıların toplamını geri döndüren
//metodu yazınız ve kullanınız.

//Örnek; int sonuc = ToplamHesapla(sayilar);
int[] sayilar = { 3, 5, 8 };

int DiziyiTopla(int[] dizi)
{
    //dizi ----> sayilar
    int toplam = 0;
    for(int i=0;i<dizi.Length;i++)
    {
        toplam += dizi[i];
    }

    return toplam;
}

Console.WriteLine($"Dizi toplamı {DiziyiTopla(sayilar)}");

//Soru: Kendisine verilen tam sayı dizisindeki 
//sayıların ortalamasını hesaplayıp döndüren bir metot yazınız.
//Ortalama ne demek???????????
//kendisine verilen sayıların hepsini toplayan ve sayı adedine bölen 

int[] yeniSayilar = { 3, 5, 6 };

double OrtalamaBul(int[] dizi)
{
    double toplam = DiziyiTopla(dizi);
    /*
    double toplam = 0;
    for(int i = 0; i<dizi.Length;i++)
    {
        toplam += dizi[i];
    }
    */

    return toplam / dizi.Length;
}

Console.WriteLine($"Ortalama {OrtalamaBul(yeniSayilar)}");
//Soru: Rastgele 3 adet sayı tutan ve bunları bir dizi olarak
//geriye dönen bir metot yazınız.
//Geriye dönen sayıları ekrana yazdırın.

//int[] sayilar = Rastgele3Sayi();

int[] Rastgele3Sayi()
{
    int[] sayilar = new int[3];//0, 0, 0
    //?????
    //?????
    return sayilar; 
}





















