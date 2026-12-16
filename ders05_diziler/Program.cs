//DİZİLER (ARRAYS) []
//int sayi = 5; //Tek bir değer saklanır
//int[] sayilar = { 1, 2, 3, 4, 5 };// 5 değeri var

//int tam sayı değişken tipi
//int[] tam sayı dizisi değişken tipi
//double[] ondalıklı sayı dizisi değişken tipi
//****Tüm elemanlar aynı tipten olmak zorundadır.****
//****Diziler sabit boyutludur. Boyutu değiştirilemez.****
//****Dizilere indeks numarası ile ulaşılır.
//****İndeks numarası 0'dan başlar.****
//**** sayilar[0] //1. elemandır
//**** dizilerdeki eleman sayısı Length ile bulunur.****
//**** sayilar.Length şeklinde kullanılır. ****
//Dizi tanımlandığı yerde ilkleme yapılabilir.
//Örnek: int[] sayilar = { 1, 2, 3, 4, 5 };
//Dizinin elemanları sonradan atanacaksa sadece
//dizi tanımlanır ve boyutu belirtilir.
//Örnek: int[] sayilar = new int[5]; //5 elemanlı bir dizi tanımlandı
//*********************************************
//Örnek; Elemanları 3,5,6,8,2,1 olan bir dizi 
//tanımlayınız ve elemanlarını ekrana yazdırınız.
//Dizinin 1.Elemanı 3 
//Dizinin 2.Elemanı 5 ....şeklinde ekrana yazdırınız.
int[] sayilar = { 3, 5, 6, 8, 2, 1 };

//Console.WriteLine($"Dizinin 1.elemanı {sayilar[0]}");
//Console.WriteLine($"Dizinin 2.elemanı {sayilar[1]}");

for(int i = 0; i < sayilar.Length; i++)
{
    //dizinin i. elemanına ulaşıp yazdırıyoruz
    Console.WriteLine($"Dizinin {i + 1}.elemanı {sayilar[i]}");
}
//Soru: Aynı dizideki elemanların toplamını bulan ve ekrana 
//toplamını yazan program.
//       toplam+=sayilar[i]

int toplam = 0;
for(int i = 0;i< sayilar.Length;i++)
{
    toplam += sayilar[i]; 
}
Console.WriteLine($"Dizideki sayıların toplamı {toplam}");
//Soru: Aynı dizideki en küçük ve en büyük elamanı bulan ve
//ekrana yazan programı yazınız.

int eb = int.MinValue, ek = int.MaxValue;

for(int i = 0;i<sayilar.Length; i++)
{
    if(sayilar[i] < ek)
    {
        ek = sayilar[i];//int.Parse(Console.ReadLine());
    }
    if (sayilar[i] > eb)
    {
        eb = sayilar[i];
    }
}
Console.WriteLine($"En büyük sayı {eb}, En küçük sayı {ek}");






