/*
 * Klavyeden girilen sayının pozitif yada negatif olma durumunu 
 * ekrana yazan programı yazınız.
 */
Console.WriteLine("Bir sayı girin:");
int sayi = int.Parse(Console.ReadLine());

if (sayi > 0)
{
    Console.WriteLine("Girdiğiniz sayı pozitif..");
}
else if(sayi < 0)
{
    Console.WriteLine("Girdiğiniz sayı negatif..");
}
else
{
    Console.WriteLine("Girdiğiniz sayı sıfır..");
}