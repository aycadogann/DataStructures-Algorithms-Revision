**Soru 1:**
int n = 100;                    - 1

Console.WriteLine(n);           - 1
Console.WriteLine(n * 2);       - 1
Console.WriteLine(n * 3);		- 1

**Zaman Karmaşıklığı:** 
**Benim cevabım:** 4 
**Doğru cevap:** O(1)

**Açıklama:** *Çünkü kodda herhangi bir döngü ya da girdi boyutuna bağlı işlem bulunmuyor.*


**Soru 2:**
for (int i = 0; i < n; i++)   - 1+n+1+n=2n+2
{
    Console.WriteLine(i);     - n
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:** O(n)     Döngü kaç kez çalışır?  3n+2
**Doğru cevap:** O(n)       Döngü kaç kez çalışır?  n
**Açıklama:** *Döngü i = 0 değerinden başlar ve i < n koşulu sağlandığı sürece çalışır. 
Bu nedenle döngü gövdesi n kez çalışır. Toplam işlem sayısı 3n + 2 şeklindedir. 
Sabit katsayılar ve sabit terimler göz ardı edildiğinde zaman karmaşıklığı O(n) olur.*


**Soru 3:**
for (int i = 0; i < n; i++)
{
    Console.WriteLine(i);
}

for (int j = 0; j < n; j++)
{
    Console.WriteLine(j);
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:** O(n)     
**Doğru cevap:** O(n)  
**Döngülerin çalışma sayısı:** *Birinci döngü: n kez. İkinci döngü: n kez.Toplam: n + n = 2n.*
**Soru:** Bu kod neden O(n²) değildir?
**Açıklama:** *Çünkü döngüler iç içe değil, ardışık olarak çalışmaktadır.*


**Soru 4:**
for (int i = 0; i < n; i++)  
{
    for (int j = 0; j < n; j++) 
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:** O(n²)     
**Doğru cevap:** O(n²)   
**Döngülerin çalışma sayısı:** *Birinci döngü: n kez. İkinci döngü: n kez.Toplam: n x n = n²*
**Soru:** n = 10 olduğunda ekrana kaç satır yazdırılır?   100 satır
**Açıklama:** *Çünkü döngüler iç içe çalışmaktadır.*


**Soru 5:**
for (int i = 1; i < n; i *= 2) 
{
    Console.WriteLine(i);
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    -   
**Doğru cevap:**  *O(logn)*  
**Soru:** n = 32 olduğunda ekrana hangi değerler yazdırılır?   1 - 2 - 4 - 8 - 16
**Açıklama:** *Döngüde i değişkeni her tekrarda 2 ile çarpılarak artırılır.
Bu nedenle i değeri doğrusal olarak değil, katlanarak büyür. Döngünün çalışma sayısı logaritmik olarak artar. 
Bu yüzden zaman karmaşıklığı O(log n) şeklindedir.*


**Soru 6:**
for (int i = 0; i < n; i++) 
{
    for (int j = 0; j < i; j++)
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    -   
**Doğru cevap:**  *O(n²)*  
**Döngülerin çalışma sayısı:** *Dış döngü:n  İç döngü:n-1  Toplam:n(n-1)/2*
**Soru:** n = 5 olduğunda toplam kaç yazdırma işlemi gerçekleşir?   0+1+2+3+4=10
**Açıklama:** *İç döngü, dış döngünün i değerine bağlı olarak çalışır. 
Her tekrarda iç döngünün çalışma sayısı bir artar. Toplam işlem sayısı n(n-1)/2 olur. 
Sabit katsayılar ve düşük dereceli terimler göz ardı edildiğinde zaman karmaşıklığı O(n²) şeklindedir.*


**Soru 7:**
for (int i = 0; i < n; i++)
{
    for (int j = 1; j < n; j *= 2)
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    *O(n²)*   
**Doğru cevap:**    *O(n log n)*
**Açıklama:**  Dış döngü n kez calışıyor ama iç döngü log₂(n) çalışıyor. Döngüler iç içe olduğu için çarpıyoruz, 
sonuç olarak O(n log n) kez çalışmış olur.


**Soru 8:**
int[] numbers = new int[n];   

for (int i = 0; i < n; i++)    
{
    numbers[i] = i * 2;    
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    *O(n²)*   
**Doğru cevap:**    *O(n)*
**Ek alan karmaşıklığı:** *O(n)* 


**Soru 9:**
int total = 0;

for (int i = 0; i < numbers.Length; i++)
{
    total += numbers[i];
}

Console.WriteLine(total);

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    *O(n)*   
**Doğru cevap:**    *O(n)*
**Mevcut dizi hariç ek alan karmaşıklığı:** *O(1)* 


**Soru 10:**
for (int i = 0; i < n; i++)
{
    Console.WriteLine(i);
}

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaşıklığı:** 
**Benim cevabım:**    *O(n²)*   
**Doğru cevap:**    * *
**Sadeleştirilmiş Big O gösterimi:** *O(n²)* 