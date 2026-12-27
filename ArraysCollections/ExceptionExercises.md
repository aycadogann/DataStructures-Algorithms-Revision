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
**Öğrenci sistemde bulunmasına rağmen neden hata mesajı yazdırılıyor?** Büyük/küçük harf duyarlılığı kontrol edilmiyor

**Doğru cevap:** * İki kez bulunamadı, ardından bulundu mesajı yazılır.
Bulunamadı kontrolü döngü sonrasında yapılmalıdır.*

**Arama algoritmasının düzeltilmiş halini yaz.**

List<string> students = new List<string>()
{
    "Ayca", "Deniz", "Ece"
};

string target = "Ece";
bool bulduMu=false;
foreach (string student in students)
{
    if (student == target)
    {
        Console.WriteLine("Öğrenci bulundu.");
        bulduMu=true;
        break;
    }
}
if(bulduMu)
{
      Console.WriteLine("Öğrenci bulunamadı.");
}


**Soru 3:**
Dictionary<int, string> students =
    new Dictionary<int, string>();

students.Add(101, "Ayca");
students.Add(102, "Deniz");
students.Add(101, "Ece");

Console.WriteLine(students.Count);

**Program çalışırken ne olur?** Hata verir. Çünkü aynı key değerine sahip veri eklenmeye çalışıyoruz.
**Aynı anahtarın ikinci kez eklenmesini nasıl engellersin?** TryAdd() metodu ile eklemeyi denerim, ekleyemezse false döner.

**Program çalışırken ne olur?** ArgumentException 
**Aynı anahtarın ikinci kez eklenmesini nasıl engellersin?** ContainsKey() ile key değeri var mı kontrol edilir


**Soru 4:**
Stack<string> completedOrders = new Stack<string>();

string order = "ORD-1001";

completedOrders.Push(order);

bool paymentSuccessful = false;

if (!paymentSuccessful)
{
    Console.WriteLine("Sipariş oluşturulamadı.");
}

Console.WriteLine(completedOrders.Count);

**Sipariş başarısız olmasına rağmen Stack içerisinde neden kayıt bulunuyor?** *Çünkü completedOrders.Push(order); satırı siparişin başarı durumuna göre çalışmyor.*
**Stack'e ekleme hangi aşamada yapılmalı?** *if()'ten sonra yapılmalı*
**Kodun düzeltilmiş halini yaz.**

Stack<string> completedOrders = new Stack<string>();

string order = "ORD-1001";


bool paymentSuccessful = false;

if (!paymentSuccessful)
{
    Console.WriteLine("Sipariş oluşturulamadı.");
}
else
{
    completedOrders.Push(order);
}

Console.WriteLine(completedOrders.Count);


**Soru 5:**
LinkedList<int> numbers = new LinkedList<int>();

Console.WriteLine(numbers.First.Value);

numbers.RemoveFirst();

**Kodda gerçekleşebilecek hataları ayrı ayrı açıkla.** Atama yapılmamış, liste boş ama ekrana yazdırılmaya çalışılıyor ve yine liste boşken eleman çıkarıyor
*Listenin boş olma durumunu kontrol ederek kodu yeniden yaz.**

LinkedList<int> numbers = new LinkedList<int>();

if(numbers.Count!=0)
{
Console.WriteLine(numbers.First.Value);
numbers.RemoveFirst();
}


Birinci hata: Liste boş olduğu için numbers.First değeri null olur. Dolayısıyla .Value üzerinden elemana erişmeye çalışmak NullReferenceException hatasına neden olur.

İkinci hata: Liste boşken RemoveFirst() çağrılırsa InvalidOperationException oluşur.

**Doğru cevap:** *irst null olduğu için NullReferenceException oluşur. RemoveFirst() tek başına boş listede çağrılırsa InvalidOperationException oluşur.
Önce Count veya First kontrol edilmelidir.*