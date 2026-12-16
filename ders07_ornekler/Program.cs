

//Soru: Sayısal loto oyunu için rastgele 1-49 arasında
//6 adet sayı üretilmesi gerekmektedir.
//6 elemanı bulunan bir dizi tanımlayarak 6 adet sayı
//üreterek bu dizi içine saklayınız.
//Sonrasında bu sayıları ekrana sırasıyla yazdırınız.

//Üretilen Sayılar: 6, 28, 33, 2, 16, 24,
/*
int[] sayilar = new int[6];//0, 0, 0, 0, 0, 0
Random rastgele = new();
for (int i = 0; i < sayilar.Length; i++)
{
    bool VarMi = false;
    int sayi;
    do
    {
        sayi = rastgele.Next(1, 49);
        for (int j = 0; j < i; j++)
        {
            if (sayilar[j] == sayi)
                VarMi = true;
        }
    } while (VarMi);

    sayilar[i] = sayi;
 
    Console.Write($"{sayilar[i]},");
}
*/
//6 adet bir birinden farklı sayı üretilmesi gerekmektedir.
//6 elemanı bulunan bir dizi tanımlayarak 6 adet sayı
//üreterek bu dizi içine saklayınız.
//Sonrasında bu sayıları ekrana
//küçükten büyüğe(büyükten küçüğe)sıralayarak yazdırınız.
//Örnek; 23, 35, 38, 46, 47, 48
int[] sayilar = new int[6];
Random rastgele = new Random();
//1. For ile rastgele 6 sayıyı sakla
for(int i = 0;i < 6;i++)
{
    int sayi = rastgele.Next(1, 49);
    sayilar [i] = sayi;
}
//2. For ile Sıralama yap
for (int i = 0; i < 6; i++)
{

}
//3. For ile Ekrana yazdır
for (int i = 0; i < 6; i++)
{
    Console.Write($"{sayilar[i]}, ");
}

