/*
 * Klavyeden girilen yaş değerine göre 
 * bir kişinin durumunu ekrana yazan programı yazın.
 * 0-15 Çocuk
 * 16-30 Genç
 * 31-55 Olgun
 * 56-70 Tecrübeli
 * 71----- Yaşlı
*/
/*
 * Klavyeden girilen Sıcaklık değerine göre 
 * havanın durumunu ekrana yazan programı yazın.
 * Sıfırın Altı Çok Soğuk
 * 0-10 Soğuk
 * 10-20 Serin
 * 21 - 30 Sıcak
 * 31-> Çok Sıcak
 * 
*/

/*
 Klavyeden girilen sayının tek mi, çift mi olduğunu
bulan programı yazınız.
 */
/*
Console.WriteLine("Lütfen bir sayı girin:");
int sayi = int.Parse(Console.ReadLine());

int kalan = sayi % 2; //ya 1-Tek yada 0-Çift
if (kalan == 1)
{
    Console.WriteLine("Sayı Tek");
}
else
{
    Console.WriteLine("Sayı Çift");
}
*/

/*
 * Bir öğrencinin genel ortalamasını ve devamsızlık
 * gün sayısını klavyeden girdiğinizde
 * duruma göre belge alıp almayacağı, 
 * sınıfı geçip geçmeyeceği, neden sınıfı geçemeyeceği,
 * gibi bilgileri ekranan yazan uygulama.
 * Ortalaması>=85 -- TAKDİR
 * Ortalaması>=70 -- TEŞEKKÜR
 * Ortalaması>=50 -- DİREK GEÇTİ
 * Değilse---------- ORTALAMADAN KALDI
 * devamsızlık>=5 Belge alamaz
 * devamsızlık>=10 DEVAMSIZLIKTAN KALDI
 */
/*
Console.WriteLine("Ortalamanızı girin:");
int ort =  int.Parse(Console.ReadLine());
Console.WriteLine("Devamsızlık girin:");
int gun = int.Parse(Console.ReadLine());

if(gun >= 10)
{
    Console.WriteLine("DEVSMSIZLIKTAN KALDINIZ");
}
else
{
    if(ort>=85)
    {
        if (gun < 5)
            Console.WriteLine("Takdir Belgesi Aldınız");
        else
            Console.WriteLine("Devamsızlık 5 Gün ve Üstü Belge Yok");
    }
    else if (ort >= 70)
    {
        if (gun < 5)
            Console.WriteLine("Teşekkür Belgesi Aldınız");
        else
            Console.WriteLine("Devamsızlık 5 Gün ve Üstü Belge Yok");
    }
    else if(ort>=50)
    {
        Console.WriteLine("Doğrdan sınıf Geçtiniz");
    }
    else    //Direk 50 aşağısı
    {
        Console.WriteLine("Ortalamdan sınıfta Sınıfta Kaldınız");
    }

}

 Kullanıcıdan cinsiyeti(E/K)(e/k), boyunu (cm cinsinden) ve kilosunu alarak(kg) vücut kitle 
endeksini hesaplayan bir program yazınız. 
VKE=Kilo(Kg)/boy(metre)*boy(metre)
    Buna göre:
*Kadınlar için
    VKE<19 -> Zayıf
    19<= VKE < 24 -> Normal
    24<= VKE < 30 -> Fazla Kilolu
    VKE>=30 -> Obez
*Erkekler için
    VKE<20 -> Zayıf
    20<= VKE < 25 -> Normal
    25<= VKE < 30 -> Fazla Kilolu
    VKE>=30 -> Obez
* Cinsiyet bilgisi (E/K)(e/k) dışında girilirse "Geçersiz Cinsiyet" uyarısı vererek 
program sonlansın

*/

//"85" --->  85

Console.Write("Kilonuzu Giriiniz kg ");
int kilo = int.Parse(Console.ReadLine());
Console.Write("Boynuzu Girin cm ");
double boy = double.Parse(Console.ReadLine());
double metreBoy = boy / 100;
Console.Write("Cinsiyetinizi girin E/K e/k ");
string cinsiyet = Console.ReadLine();
double vke = kilo / (metreBoy * metreBoy);
Console.WriteLine($"VKE = {vke}");

if (cinsiyet == "E" || cinsiyet == "e")
{
    if (vke < 20)
    {

        Console.WriteLine("Zayıf");
    }
    else if (vke < 25)
    {
        Console.WriteLine("Normal");
    }
    else if (vke < 30)
    {
        Console.WriteLine("Fazla kilolu");
    }
    else
    {
        Console.WriteLine("Obez");
    }
}
else if (cinsiyet == "K" || cinsiyet == "k")
{
    if (vke < 19)
    {
        Console.WriteLine("Zayıf");
    }
    else if (vke < 25)
    {
        Console.WriteLine("Normal");
    }
    else if (vke < 30)
    {
        Console.WriteLine("Fazla kilolu");
    }
    else
    {
        Console.WriteLine("Obez");
    }
}
else
{
    Console.WriteLine("Geçersiz Cinsiyet");
}