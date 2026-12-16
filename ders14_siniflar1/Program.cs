using ders14_siniflar1;

Personel kisi1 = new();
kisi1.ad = "Serkan";
kisi1.soyad = "Zirek";
kisi1.yas = 45;
kisi1.calistigiYil = 20;
kisi1.maas = 40000.00;


Personel kisi2 = new();

kisi2.ad = "Sinan";
kisi2.soyad = "Ürün";
kisi2.yas = 40;
kisi2.calistigiYil = 16;
kisi2.maas = 36500.35;

kisi1.personelBilgileriGoster();
kisi1.ZamYap(10);
kisi1.personelBilgileriGoster();

//kisi1.ZamYap(24);//%24 Zam yapılacak
//kisi1.personelBilgileriGoster();