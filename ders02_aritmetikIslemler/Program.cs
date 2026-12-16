/*
-İki sayı tanımlayarak toplamlarını ekranda gösterin
-3 sayının ortalamasını ekranda gösterin
 */

int a = 45, b = 30;
int toplam = a + b;

Console.WriteLine("1.Sayı:" + a);//+ metinleri birleştirir
Console.WriteLine($"2.Sayı:{b}");//interpolasyon

Console.WriteLine($"İki sayının toplamı: {toplam} dır.");

int s1 = 60, s2 = 70, s3 = 40;

//double =  (int + int + int) / double
double ortalama = (s1 + s2 + s3) / 3.0;

Console.WriteLine($"{s1} ve {s2} ve {s3} ortalaması: {ortalama}");