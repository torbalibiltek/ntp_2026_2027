//Soru: 2 öğrenciye ait Ad, Soyad, Boy, Kilo
//bilgilerini klavyeden alıp alt alta Ekrana yazdıran
//hangi öğrebcinin daha uzun boylu olduğunu da yazdıran program.
//Örnek:
//Ad           Soyad         Boy     Kilo
//-----------------------------------------
//Ali          Yılmaz        1.80    75
//Ayşe         Demir         1.70    60
//Boyu daha uzun olan öğrenci: Ali Yılmaz
string ad1, soyad1, ad2, soyad2;
double boy1, boy2;
int kilo1, kilo2;

Console.Write("1. öğrencinin Adını Giriniz: ");
ad1 = Console.ReadLine();
Console.Write("1. öğrencinin Soyadını Giriniz: ");
soyad1 = Console.ReadLine();
Console.Write("1. öğrencinin boyunu Giriniz: ");
boy1 = double.Parse(Console.ReadLine());
Console.Write("1. öğrencinin kilosunu Giriniz: ");
kilo1 = int.Parse(Console.ReadLine());
Console.Write("2. öğrencinin Adını Giriniz: ");
ad2 = Console.ReadLine();
Console.Write("2. öğrencinin Soyadını Giriniz: ");
soyad2 = Console.ReadLine();
Console.Write("2. öğrencinin boyunu Giriniz: ");
boy2 = double.Parse(Console.ReadLine());
Console.Write("2. öğrencinin kilosunu Giriniz: ");
kilo2 = int.Parse(Console.ReadLine());
Console.WriteLine("Ad     Soyad     Boy     Kilo");
Console.WriteLine("-----------------------------------------");
Console.WriteLine($"{ad1,-15}{soyad1,-15}{boy1,-5}{kilo1,-5}");
Console.WriteLine($"{ad2,-15}{soyad2,-15}{boy2,-5}{kilo2,-5}");
if (boy1 > boy2)
{
    Console.WriteLine($"{ad1} {ad2} den uzundur");
}
else
{
    Console.WriteLine($"{ad2} {ad1} den uzundur");
}





