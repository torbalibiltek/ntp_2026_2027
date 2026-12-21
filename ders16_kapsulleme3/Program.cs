/* bir Kitap sınıfı tasarlayınız.
 Kitabın ad, yazarı, sayfa adeti, raf numarası, dolap numarası, ödünc durumu
bilgileri saklanıyor. 
Kuralar:
1 ödünç durumu dışarıdan müdahele ile degiştirilemiyor.
2 ödünç durumu dışarıdan sadece okunabiliyor.
3 ödünç al methoduna kitap ödünçte ise uyarı mesajı, işlem başarılı ise 
onay mesajı vermesini sağlayın.
4 iade et methoduy kitabın iade edilmesini sağlayın.*/

//kitap.OduncAl(); //eğer daha önce ödünç alınmadıysa
//oduncDurumunu True yapması gerekir
//daha önce ödnç alındıysa "Kitap başkası tarafından ödünç alınmıştır"
//kitap.IadeEt();
//oduncDurumunu False yapacak

using ders16_kapsulleme3;

Kitap kitap1 = new();
kitap1.Ad = "Harry Potter";
kitap1.Yazar = "Mahmut TUNCER";
kitap1.SayfaAdedi = 1000;
kitap1.RafNo = 13;
kitap1.DolapNo = "A";
kitap1.OduncAl();
kitap1.IadeEt(); 
kitap1.OduncAl();

Console.WriteLine($"Kitabın bulunduğu yer: {kitap1.BulunduguYer}");
