//Soru:
//1-Klavyeden girilen 5 öğrencinin boyunu(cm)
//bir dizide saklayın.
//2-Sonrasında diziyi ekrana yazdırın.
//3-En uzun boylu öğrencinin boyunu yazdırın.

double[] boylar = new double[5];
double eub = int.MinValue;int kac = 0;
//boylar = {0,0,0,0,0}
for(int i = 0;i<boylar.Length;i++)
{
    Console.WriteLine($"Lütfen {i+1}.Öğrencinin boyunu girin:");
    double boy = double.Parse(Console.ReadLine());

    boylar[i] = boy;
}
for (int i = 0; i < boylar.Length; i++)
{
    Console.WriteLine($"{i + 1} . öğrenci boyu : {boylar[i]}");
    if (boylar[i] > eub)
    {
        eub = boylar[i];
        kac = i;
    }
}
Console.WriteLine($"En uzun boylu {kac}. öğrenci, boyu {eub} cm");
//Ödev1: İçinde isimler olan uznluğu 10 olan bir dizi tanımlayın.
//{"Mustafa", "Başar, "Abdi"} gibi
//Sonrasında Kullanıcıdan aradığı kişinin adını klavyeden yazması istesin.
//Aranılan kişi dizide var ise "Aradığınız ... kişisi ...sırada bulundu." yazmalı.
//Aranılan kişi dizide yok ise "Aradığınız kişi bulunamadı." yazmalı.


//Ödev2: 6 elemanlı sayısal bir dizi tanımlayın.
//Sonrasında klavyeden 6 adet değer girilerek bu diziye atanmalı.
//son girdiğiniz sayı daha önce dizi de bulunmamalı. 
//Eğer girilen sayı dizide zaten var ise "Sayı daa önce girilmiş" yazmalı ve
//Sayıyı tekrar girmemizi istemeli.
//Tüm sayılar girildiğinde diziyi ekrana yazdırın. Örnek; 3, 4, 7, 1 gibi

//Ödev3: Klavyeden girilen 10 sayının ortalamasını bulan ve ortalamaya en yakın olan
//sayının yerini ve sayıyı gösteren program.
//3, 4, 5, 16  ort: 7  ortalamaya en yakın sayı  3.sıradaki 5 tir. 






















