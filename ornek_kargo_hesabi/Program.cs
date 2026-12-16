/*
 * Bir e-ticaret sitesinde kargo ücreti 40 TL dir.
 * Sepet tutarı 500 TL veya üzerinde ise kargo ücretsizdir.
 * Buna göre klavyeden sepet tutarı girilen alışveriş için
 * Toplam ödenecek tutarı hesaplayan programı yazınız.
 */

// GENELLİKLE ÇOĞU SORULARDA
// 1- Klavyeden değer okunur
// 2- Okunan değer tip dönüşümü yapılması gerekiyorsa yapılır
// 3- Hesaplamalar gerçekleştirilir
// 4- Var ise koşula bağlı işlemler yapılır
// 5- Sonuçlar ekrana yazdırılır

int kargo = 40;
Console.Write("Lütfen sepet tutarını girin:");
//string okunan = Console.ReadLine(); **** python da *input* burada *Console.ReadLine()*
//int sepet = int.Parse(okunan);
int sepet = int.Parse(Console.ReadLine());

if (sepet >= 500)
{
    Console.WriteLine("Kargo ücreti alınmamıştır.");
    Console.WriteLine($"Ödemeniz gereken tutar {sepet} TL.");
}
else
{
    Console.WriteLine($"Kargo ücreti {kargo} TL.");
    Console.WriteLine($"Ödemeniz gereken tutar {sepet + kargo} TL.");
}