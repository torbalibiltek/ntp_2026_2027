//1-SayiOku adında parametre olarak verilen mesajı
//ekrana yazan ve geriye klavyeden girilen bir tam sayı
//dönen bir metod yazınız
int sayiOku(string mesaj)
{
    Console.Write(mesaj);
    int sayi = int.Parse(Console.ReadLine());
    return sayi;
}
//Örnek Kullanım:
//int sayi = sayiOku("Lütfen bir sayı giriniz:");
//***************************************************************************************************
//2-Topla adında ve iki tam sayı parametre olarak alan ve geriye
//bu sayıların toplamını dönen bir metod yazınız.
//Örnek Kullanım:
// int sonuc = topla(5,6);
int topla(int a,int b)
{
    return a + b;
}

//3-Bu metodları kullanarak klavyeden gieilen iki sayının toplamını
//hesaplayan ve sonucu ekrana yazan uygulama yazınız.

//Örnek:
int s1 = sayiOku("1. Sayıyı gir:");
int s2 = sayiOku("2. Sayıyı gir:");
int sonuc = topla(s1, s2);
Console.WriteLine($"Sayıların Toplamı: {sonuc}");
//parametre olarak girilen 3 sayı içerisinde en büyük olan sayıyı geri döndüren 
//buyukBul isimli bir method geliştiriniz.
//örnek kullanım int buyuk=buyukBul(5,8,4);
int buyukBul(int s1,int s2,int s3)
{
    int enb = 0;
    if(s1>s2 && s1 > s3)
    {
        enb = s1;
    } else if (s2 > s3)
    {
        enb = s2;
    }
    else
    {
        enb = s3;
    }
    return enb;
}
int enBuyuk = buyukBul(12, 15, 8);
Console.WriteLine(enBuyuk);
//parametre olarak girilen sayının faktöriyelini hesaplayarak geriye döndüren
//bir method geliştiriniz.
// 5!=5*4*3*2*1 dir
//int sonuc=faktoriyelHesapla(5);
int faktoriyelHesapla(int sayi)
{
    int faktoriyel = 1;
    for (int i = 1; i <= sayi; i++)
    {
        faktoriyel = faktoriyel * i;
    }
    return faktoriyel;
}

int faktoriyyel = faktoriyelHesapla(8);
Console.WriteLine($"8!= {faktoriyyel}");





































