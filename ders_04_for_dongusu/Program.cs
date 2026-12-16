
//iteration = i
for(int i=1;i<=10;i++)
{
    Console.WriteLine($"{i} - Merhaba");
}

//Console.WriteLine(i);
//Soru: 1-100 arasında 3'e yada 5'e
//tam bölünebilen sayıları ekranan 
//yazan programı yazınız.

for(int i=1;i<=100; i++)
{
    
    if (i % 3 == 0||i%5==0)
    {
        Console.WriteLine($"{i} sayısı 3 e veya 5 e bölünür");
    }
}

//Soru: Klavyeden başlangıç ve bitiş aralığı girilen sayıları 
//ekrana yazan programı yazınız.
//Örnek:Başlangıç değerini girin:3
//Bitiş değerini girin:6
//3, 4, 5, 6
//Örnek:Başlangıç değerini girin:7
//Bitiş değerini girin:4
//7, 6, 5, 4
/*
Console.WriteLine("Başlangıç değerini girin:");
int bas = int.Parse(Console.ReadLine());
Console.WriteLine("Bitiş değerini girin:");
int bit  = int.Parse(Console.ReadLine());

Console.BackgroundColor = ConsoleColor.White;
Console.Clear(); //Ekranı Temizle
*/
//bas.........bit
//1, 2, 3.....5
/*
for (int i = bas; i <= bit; i++)
{
  
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write($"{i}, ");
}

for(int i = bas; i >= bit; i--)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write($"{i}, ");
}
*/
//Soru: Klavyeden girilen 10 adet sayının toplamını bulan
//ve soncu gösteren programı yazınız.
//Örnek;
//1.sayıyı girin:3
//2.sayıyı girin:7
//..sayıyı girin:1
//10.sayıyı girin:3
//Girdiğiniz sayıların toplamı 33.
/*
int toplam = 0;
for (int i = 1; i < 11; i++)
{
    Console.Write($"{i}. sayıyı girin: ");
    int sayi = int.Parse(Console.ReadLine());
    toplam += sayi;
}
Console.WriteLine($"Toplam = {toplam}");
*/
// klavyeden girilen 10 adet sayının kaç tanesinin çift
// olduğunu bulan program.
/*
Console.Clear(); //Ekranı Temizle6
int adet = 0;
for (int i = 1; i < 11; i++)
{
    Console.Write($"{i}. sayıyı girin: ");
    int sayi = int.Parse(Console.ReadLine());
    if (sayi % 2 == 0)
    {
        adet = adet+1;
    }
    
}
Console.WriteLine($"Çift sayı adeti  = {adet}");
/*
 Klavyeden girilen 10 sayı içinde 
 en büyük olanı ve en küçük olanı bulan program
 */
/*
int eb = int.MinValue; //-2147483648;
for(int i = 1; i < 11 ; i++)
{
    Console.Write($"{i}.Sayıyı Girin:");
    int sayi = int.Parse(Console.ReadLine());

    if(sayi > eb)
    {
        eb  = sayi;
    }
}
Console.WriteLine($"Girdiğiniz sayıların içinde en büyük:{eb}");
Console.WriteLine($"Girdiğiniz sayıların içinde en küçük:{ek}");
*/
/*
Klavyeden girilen sayının pozitif tam bölenlerinin 
adetini bulan program.

Console.WriteLine("Bir sayı girin:");
int sayi = int.Parse(Console.ReadLine());
int adet = 0;
for (int i = 1; i <= sayi; i++)
{
    if (sayi % i == 0)
    {
        adet++;
        Console.Write($"{i},");
    }    
}
Console.WriteLine($" {adet} adet bölen var");
//***********************************************
Klavyeden girilen sayının mükemmel sayı olup 
olmadığını bulan program. 
Kendisi hariç pozitif tam bölenlerinin toplamıda
kendisine eşit olan sayı.
 
Console.Clear();
Console.WriteLine("Bir sayı giriniz:");
int sayi = int.Parse(Console.ReadLine());
int toplam = 0;
for (int i = 1; i < sayi; i++)
{
    if (sayi % i == 0)
    {
        toplam+=i;
        Console.Write($"{i},");
    }
}
if (toplam == sayi)
{
    Console.WriteLine($"\n{sayi} mükemmel");
}
else
{
Console.WriteLine($"\n{sayi} mükemmel değil");
}

Console.Clear();
for (int i = 1; i<=10;i++)
{
    for (int j = 1; j <= 5; j++)
    {
        if (j % 2 == 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.White;
        }

        Console.Write($"{j} x {i} = {i*j}\t");
    }

    Console.WriteLine();//Alt Satıra İn
}
Console.WriteLine();
for (int i = 1; i <= 10; i++)
{

    for (int j = 6; j <= 10; j++)
    {
        if (j % 2 == 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.White;
        }

        Console.Write($"{j} x {i} = {i * j}\t");
    }

    Console.WriteLine();//Alt Satıra İn
}
//********************************************************************************************************
Aşağıdaki ekran çıktısını veren kodları yazınız.
*                      *****                          **
**                     ****                          ****
***                    ***                          ******
****                   **                            ****
*****                  *                              **

*/
Console.Clear();
for(int i =0; i <= 5; i++)
{
    for (int j = 0; j <i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
//Azalarak
for (int i = 5; i >= 0; i--)
{
    for (int j = 0; j < i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}


































