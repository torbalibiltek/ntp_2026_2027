/*Örnek:
 * Klavyeden kenar uzunluğu girilen karenin
 * alanını ve çevresini hesaplayan programı yazınız.
 */
Console.Write("Lütfen karenin kenar uzunluğunu girin:");
string okunan = Console.ReadLine();// Mesela "5"

int kenar = int.Parse(okunan);    //     int = string olmaz, atanamaz

int alan = kenar * kenar;
int cevre = kenar * 4;

Console.WriteLine("Karenin alanı = " + alan);
Console.WriteLine($"Karenin Çevresi = {cevre}");
