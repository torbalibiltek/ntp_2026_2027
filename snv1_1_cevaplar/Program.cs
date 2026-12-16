//Soru1:
/*
string adSoyad;
int iseGirisYili;
double maas;
char engelDurumu;

Console.Write("Personel Adı ve soyadı:");
adSoyad = Console.ReadLine();
Console.Write("İşe Giriş Yılı:");
iseGirisYili = int.Parse(Console.ReadLine());
Console.Write("Maaşını girin:");
maas = double.Parse(Console.ReadLine());
Console.Write("Engel Durumu (E/H):");
engelDurumu = char.Parse(Console.ReadLine());

Console.WriteLine("Personel Bilgileri:");
Console.WriteLine($"Adı ve Soyadı: {adSoyad}");
Console.WriteLine($"İşe Giriş Yılı: {iseGirisYili}");
Console.WriteLine($"Maaş: {maas}");
Console.WriteLine($"Engel Durumu: {engelDurumu}");
*/

//soru2:
/*
Console.Write("Sipariş toplamını girin:");
double siparisToplami = double.Parse(Console.ReadLine());
double esnafaKalan = siparisToplami / 100 * 75;

if (siparisToplami >= 300)
{
    esnafaKalan = esnafaKalan - 49.90;
}

Console.WriteLine($"Esnafa kalan miktar: {esnafaKalan}");
*/
//Soru3:
/*
Console.Write("Aracın otoparkta kaldığı süreyi girin (saat):");
int saat = int.Parse(Console.ReadLine());


if(saat < 2)
{
    Console.WriteLine("Ödenecek tutar: 0 TL");
}
else if (saat >= 2 && saat<6)
{
    Console.WriteLine("Ödenecek tutar: 100 TL");
}
else if (saat >=6 && saat <12)
{
    Console.WriteLine("Ödenecek tutar: 150 TL");
}
else if(saat>=12)
{
    int ekstra = saat - 12;
    Console.WriteLine($"Ödenecek tutar: {150 + ekstra * 15} TL");
}
*/
//Soru4:
/*
int sayi;
int pozitifToplam = 0, negatifToplam = 0;
do
{
    Console.Write("Bir sayı girin:");
    sayi = int.Parse(Console.ReadLine());

    if(sayi<0)
    {
        negatifToplam += sayi;
    }
    else
    {
        pozitifToplam += sayi;
    }

} while (sayi != 0);

Console.WriteLine($"Pozitif sayıların toplamı {pozitifToplam}");
Console.WriteLine($"Negatif sayıların toplamı {negatifToplam}");
*/

//Soru5:

int[] sayilar = new int[10];

for(int i = 0; i < sayilar.Length; i++)
{
    Console.Write($"{i + 1}.Sayıyı girin:");
    sayilar[i] = int.Parse(Console.ReadLine());
}

for (int i = sayilar.Length - 1; i >= 0; i--)
{
    Console.Write($"{sayilar[i]},");
}

