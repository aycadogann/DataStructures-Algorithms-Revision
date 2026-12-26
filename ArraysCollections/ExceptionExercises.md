**Soru 1:**
int[] numbers = { 10, 20, 30 };

for (int i = 0; i <= numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}

**Bu kod hangi aşamada hata verir?** *Döngüde hata verir.*
**Oluşacak exception türü nedir?** *argument out of range*
**Döngüyü düzelt:**
int[] numbers = { 10, 20, 30 };

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}



**Doğru cevap - Oluşacak exception türü nedir?** *index out of range*


**Soru 2:**
List<string> students = new List<string>()
{
    "Ayca", "Deniz", "Ece"
};

string target = "Ece";

foreach (string student in students)
{
    if (student == target)
    {
        Console.WriteLine("Öğrenci bulundu.");
        break;
    }
    else
    {
        Console.WriteLine("Öğrenci bulunamadı.");
    }
}

**Bu kodun mevcut ekran çıktısı nedir?** 
*Öğrenci sistemde bulunmasına rağmen neden hata mesajı yazdırılıyor?** Büyük/küçük harf duyarlılığı kontrol edilmiyor
*Arama algoritmasının düzeltilmiş halini yaz.**