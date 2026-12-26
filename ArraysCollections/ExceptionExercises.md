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


**Soru 3:**
Dictionary<int, string> students =
    new Dictionary<int, string>();

students.Add(101, "Ayca");
students.Add(102, "Deniz");
students.Add(101, "Ece");

Console.WriteLine(students.Count);

**Program çalışırken ne olur?** Hata verir. Çünkü aynı key değerine sahip veri eklenmeye çalışıyoruz.
**Aynı anahtarın ikinci kez eklenmesini nasıl engellersin?** TryAdd metodu ile eklemeyi denerim, ekleyemezse false döner.

**Program çalışırken ne olur?** ArgumentException 
**Aynı anahtarın ikinci kez eklenmesini nasıl engellersin?** ContainsKey() ile key değeri var mı kontrol edilir