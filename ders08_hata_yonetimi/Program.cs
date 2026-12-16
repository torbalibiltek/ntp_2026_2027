Console.WriteLine("Hata Yönetimi");


//1-Syntax error: Söz dizim hatası
//Sözdizim hatası var ise proje derlenmez.
//Söz dizim hatası derleme sırasında ortaya çıkar.

//2-Logical error: Mantıksal hata
//Kod çalışır ama hatalı sonuç verir.

//3-Run time error: Çalışma zamanı hatası
//Kod çalışır ama çalışma zamanında hata verir. 
//İstisna olştuğunda program çalışmayı durdurur ve hata mesajı verir.

//Exception handling(İstisna İşleme)
//try-catch (dene ve yakala)

/*
int a = 0;
do
{
    Console.Write("1.Sayıyı Giriniz: ");
    try
    {
        a = int.Parse(Console.ReadLine());
        break;
    }
    catch
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Bir hhata oluştu.");
        Console.ForegroundColor = ConsoleColor.White;
    }
} while (true);


int b = 0;
do
{
    Console.Write("2.Sayıyı Giriniz: ");
    try
    {
        b = int.Parse(Console.ReadLine());
        break;
    }
    catch
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Bir hhata oluştu.");
        Console.ForegroundColor = ConsoleColor.White;
    }
} while (true);



try
{
    int sonuc = a / b;
    Console.WriteLine($"Sonuç : {sonuc}");
}
catch
{
     Console.WriteLine("Bir hata oluştu. Sıfıra bölme hatası.");
}
*/
//Örnek: 10 elemanı olan boş bir tamsayı dizisi oluşturun,
//sonsuz döngü içinde kullanıcıdan index ve sayısal değeri okyup
//dizinin ilgili indeksine atayın.
//Her değişiklikten sonra diziyi ekrana yazdırın.
//Kullanıcıdan alınan index değeri -1 ise döngüden çıkın.
//*****Hata Oluşabilecek yerlerde Hata denetimini yapın.****** 

//.......
//Console.Write("Güncellemek istyediğiniz indeks:");
//indeksi okuduk
//Console.Write("Girmek istediğiniz sayı:");
//sayıyıda okudk
//dizinin[indeks] = sayı;  //dizinin ilgili indeksine sayıyı atadık



int[] sayilar = new int[10];
int index = 0;
int sayi = 0;
do
{
    Console.Write("İndex değeri gir ");
    index = int.Parse(Console.ReadLine());
    Console.Write("Sayı değeri gir ");
    sayi = int.Parse(Console.ReadLine());
    try
    {
        sayilar[index] = sayi;
    }
    catch
    {
        Console.WriteLine("İndex numarası hatalı idi");
    }
} while (index!=-1);
for (int i = 0; i < sayilar.Length; i++)
{
    Console.WriteLine($"sayilar[{i}]={sayilar[i]}");
}

















