//Kuullanıcının haftanın günlerinden
//bir seçim yapmasını istiyoruz. 
//Seçimi günün sıra numarası ile yapacak.
//Buna göre seçtiği günün ismini
//ekrana yazan programı yazınız.

//Örnek; Bir gün seçiniz(1-7): 2
//Salı'yı Seçtiniz...
//Örnek; Bir gün seçiniz(1-7): 8
//Hatalı Seçim...
Console.Write("Bir gün seçiniz(1-7):");
int gun = int.Parse(Console.ReadLine());
//string gun2 = Console.ReadLine();
//if(gun2=="1")

switch(gun)
{
    case 1:   //1.Durum
     Console.WriteLine("Pazartesi'yi seçtiniz...");break;
    case 2: Console.WriteLine("Salı'yı seçtiniz...");break;
    case 3: Console.WriteLine("Çarşamba'yı seçtiniz..."); break;
    case 4: Console.WriteLine("Perşembe'yi seçtiniz..."); break;
    case 5: Console.WriteLine("Cuma'yı seçtiniz..."); break;
    case 6: Console.WriteLine("Cumartesi'yi seçtiniz..."); break;
    case 7: Console.WriteLine("Pazar'ı seçtiniz..."); break;
    default:Console.WriteLine("Hatalı gün seçtiniz..");break;

}






/*
if(gun == 1)
{
    Console.WriteLine("Pazartesi'yi seçtiniz...");
}
else if (gun == 2)
{
    Console.WriteLine("Salı'yı seçtiniz...");
}
else if (gun == 3)
{
    Console.WriteLine("Çarşamba'yi seçtiniz...");
}
else if (gun == 4)
{
    Console.WriteLine("Perşembe'yi seçtiniz...");
}
else if (gun == 5)
{
    Console.WriteLine("Cuma'yı seçtiniz...");
}
else if (gun == 6)
{
    Console.WriteLine("Cumartesi'yi seçtiniz...");
}
else if (gun == 7)
{
    Console.WriteLine("Pazar'ı seçtiniz...");
}
else
{
    Console.WriteLine("Hatalı Seçim Yaptınız...");
}
*/


