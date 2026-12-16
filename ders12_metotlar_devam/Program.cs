//verilen aralıkta(örn 1-100) 
//rastgele 6 sayı üreten ve bize geri veren
//bir metot yazınız
/*
bool SayiVarMi(int[] dizi, int aranan)
{
    //5,2,3,8
    for(int i=0;i<dizi.Length;i++)
    {
        if (dizi[i] == aranan)//buldum
        {
            return true;
        }
    }
    return false;
}

int[] rastgele6(int bas, int son)
{
    int[] sayilar = new int[6];//0,0,0,0,0,0

    Random rast = new();
    for (int i = 0; i < 6; i++)
    {
        //8,6,0,0,0,0
        int sayi = rast.Next(bas, son);//6
        //Dizide var mı kontrol et**************
        bool varMi = SayiVarMi(sayilar, sayi);
        if(varMi == true)
        {
            i--;
            continue;//i yi artıracak sonrakine geçecek
        }

        sayilar[i] = sayi;
    }

    return sayilar;
}


int[] uretilenSayilar = rastgele6(3, 10);//çağırdım

for (int i = 0; i < 6; i++)
    Console.Write($"{uretilenSayilar[i]}, ");
*/
/*
//methoda gönderilen fiyat ve kdv oran bilgisine göre geriye
//kdvli fiyatı hesaplayarak geri döndüren bir method yazınız.

double kdvHesapla(double fiyat,double kdvOran=20)//varsayılan parametre
{
    double kdv = (fiyat / 100) * kdvOran;
    return fiyat + kdv;
}

var kdvliFiyat = kdvHesapla(100, 20);
var kdvliFiyat2 = kdvHesapla(100);
*/
/*
//methoda gönderilen fiyat ve indirim oran göre indirimli fiyatı
//geriye döndüren bir method geliştirin varsayılan indirim oranı 0 dır
double indirimHesapla(double fiyat, double indirimOranı = 0)
{
    double indirimliFiyat = fiyat / 100 * indirimOranı;
    return fiyat - indirimliFiyat;
}

var indirimliFiyat = indirimHesapla(100, 20);
Console.Write($"indirimli fiyat: {indirimliFiyat}");

void selamla(string mesaj = "Merhaba",string ad="Ayşe")
{
    Console.WriteLine($"{mesaj} {ad}");
}

selamla();//Merhaba Ayşe
selamla("ali");//ali Ayşe
selamla("Murat", "Günaydın");//Murat Günaydın
*/

//*********************************************
//OVERLOADING - AŞIRI YÜKLEME
int topla(int a, int b)
{
    return a + b;
}

int topla(string a, string b)
{
    return int.Parse(a) + int.Parse(b);
}

Console.WriteLine($"Toplam: {topla(3, 5)}");
Console.WriteLine($"Toplam: {topla("3", "5")}");































