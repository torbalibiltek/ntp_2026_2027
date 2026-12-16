/*********Menü*********************************************
 * ----------------------------
        [1]Sayı Girişi
        [2]Sayıların toplamı
        [3]Sayıların farkı
        [4]Sayıların çarpımı
        [0]Çıkış
        Seçiminiz: 
*/
int secim = 0;
int sayi1=0, sayi2=0;
do
{
    Console.WriteLine("***********Menü***************");
    Console.WriteLine("------------------------------");
    Console.WriteLine("[1]Sayı Girişi");
    Console.WriteLine("[2]Sayıların toplamı");
    Console.WriteLine("[3]Sayıların farkı");
    Console.WriteLine("[4]Sayıların çarpımı");
    Console.WriteLine("[0]Çıkış");
    Console.Write("Seçiminiz:");
    secim = int.Parse(Console.ReadLine());
    if (secim == 1)
    {
        Console.Write("Birinci sayıyı gir : ");
        sayi1=int.Parse(Console .ReadLine());
        Console.Write("İkinci sayıyı gir : ");
        sayi2 = int.Parse(Console.ReadLine());
    }
    else if (secim == 2)
    {
        int islem = sayi1 + sayi2;
        Console.WriteLine($"sayıların toplamı {islem}");
        Console.WriteLine($"Devam Etmek için bir tuşa basın...");
        Console.ReadKey();
    }
    Console.Clear();
} while (secim!=0);
