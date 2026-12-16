/*
 while(şart)
{
kodlar
}
 */
int i = 1;
while (i<=10)
{
    Console.WriteLine(i+" Merhaba");
    i++;
}

//for (int i = 1; i <= 10; i++) 

//Klavyeden şifreyi girmsini isteyen ve girilen şifre yanlış
//olduğu sürece tekrar girmesini isteyen c# programı
//Not: Şifre: 1234 ve break deyimini kullanmadan
/*
int sifre = 0;
while(sifre !=1234) //Devam etme şartım şifre yanlış olduğu sürece
{
    Console.WriteLine("sifrenizi giriniz : ");
    sifre = int.Parse(Console.ReadLine());
    //sifre == 1234    ------> Doğru
    //sifre != 1234    ------> Yanlış
}

Console.WriteLine("****** Hoş Geldiniz ******");

 //**********************************************************************
Klavyeden 0 girilinceye kadar, girilen sayıları toplayan programı yazınız. 
*/
int toplam = 0;
int sayi = 1;
while (sayi!=0)
{
    Console.Write("Satu girin : ");
    sayi = int.Parse(Console.ReadLine());
    toplam += sayi;
}
Console.WriteLine($"Toplam = {toplam}");
/*
do{
kodlar
}while(şart);
 
 */
//*****Aşağıdaki örnekleri do-while döngüsü ile yapınız*******
//1-Klavyeden şifreyi girmsini isteyen ve girilen şifre yanlış
//olduğu sürece tekrar girmesini isteyen c# programı
//Not: Şifre: 1234 ve break deyimini kullanmadan
//***********************************************************************
//2-Klavyeden 0 girilinceye kadar, girilen sayıları toplayan programı yazınız.
/* 
 * Ödev:
*****************************Menü*********************************************
                            [1]Sayı Girişi
                            [2]Sayıların toplamı
                            [3]Sayıların farkı
                            [4]Sayıların çarpımı
                            [0]Çıkış
                            Seçiminiz: 
*/


































