**Soru 1:**
Aşağıdaki dizinin ikinci en büyük farklı elemanını bulan algoritmayı yaz.

int[] numbers = { 15, 42, 8, 91, 42, 36, 91 };

**Benim cevabım:**  ----
**Doğru cevap:**

int enBuyuk=int.MinValue;
int ikinciEnBuyuk=int.MinValue;

foreach(var sayi in numbers)
{
	if(sayi>enBuyuk)
	{
		ikinciEnBuyuk=enBuyuk;
		enBuyuk=sayi;
	}	
	else if(sayi > ikinciEnBuyuk && sayi < enBuyuk)
	{
		ikinciEnBuyuk=sayi;
	}
}
if (ikinciEnBuyuk == int.MinValue)
{
    Console.WriteLine("İkinci farklı en büyük sayı bulunamadı.");
}
else
{
    Console.WriteLine("İkinci en büyük sayı: " + ikinciEnBuyuk);
}
