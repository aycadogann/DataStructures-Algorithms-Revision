**Soru 1:**
int n = 100;                    - 1

Console.WriteLine(n);           - 1
Console.WriteLine(n * 2);       - 1
Console.WriteLine(n * 3);		- 1

**Zaman Karmaþýklýðý:** 
**Benim cevabým:** 4 
**Doðru cevap:** O(1) 
**Açýklama:** *Çünkü kodda herhangi bir döngü ya da girdi boyutuna baðlý iþlem bulunmuyor.*

**Soru 2:**
for (int i = 0; i < n; i++)   - 1+n+1+n=2n+2
{
    Console.WriteLine(i);     - n
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:** O(n)     Döngü kaç kez çalýþýr?  3n+2
**Doðru cevap:** O(n)       Döngü kaç kez çalýþýr?  n
**Açýklama:** *Döngü i = 0 deðerinden baþlar ve i < n koþulu saðlandýðý sürece çalýþýr. 
Bu nedenle döngü gövdesi n kez çalýþýr. Toplam iþlem sayýsý 3n + 2 þeklindedir. 
Sabit katsayýlar ve sabit terimler göz ardý edildiðinde zaman karmaþýklýðý O(n) olur.*

**Soru 3:**
for (int i = 0; i < n; i++)
{
    Console.WriteLine(i);
}

for (int j = 0; j < n; j++)
{
    Console.WriteLine(j);
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:** O(n)     
**Doðru cevap:** O(n)  
**Döngülerin çalýþma sayýsý:** *Birinci döngü: n kez. Ýkinci döngü: n kez.Toplam: n + n = 2n.*
**Soru:** Bu kod neden O(n²) deðildir?
**Açýklama:** *Çünkü döngüler iç içe deðil, ardýþýk olarak çalýþmaktadýr.*

**Soru 4:**
for (int i = 0; i < n; i++)  
{
    for (int j = 0; j < n; j++) 
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:** O(n²)     
**Doðru cevap:** O(n²)   
**Döngülerin çalýþma sayýsý:** *Birinci döngü: n kez. Ýkinci döngü: n kez.Toplam: n x n = n²*
**Soru:** n = 10 olduðunda ekrana kaç satýr yazdýrýlýr?   100 satýr
**Açýklama:** *Çünkü döngüler iç içe çalýþmaktadýr.*


**Soru 5:**
for (int i = 1; i < n; i *= 2) 
{
    Console.WriteLine(i);
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:**    -   
**Doðru cevap:**  *O(logn)*  
**Soru:** n = 32 olduðunda ekrana hangi deðerler yazdýrýlýr?   1 - 2 - 4 - 8 - 16
**Açýklama:** *Döngüde i deðiþkeni her tekrarda 2 ile çarpýlarak artýrýlýr.
Bu nedenle i deðeri doðrusal olarak deðil, katlanarak büyür. Döngünün çalýþma sayýsý logaritmik olarak artar. 
Bu yüzden zaman karmaþýklýðý O(log n) þeklindedir.*

**Soru 6:**
for (int i = 0; i < n; i++) 
{
    for (int j = 0; j < i; j++)
    {
        Console.WriteLine(i + j);
    }
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:**    -   
**Doðru cevap:**  *O(n²)*  
**Döngülerin çalýþma sayýsý:** *Dýþ döngü:n  Ýç döngü:n-1  Toplam:n(n-1)/2*
**Soru:** n = 5 olduðunda toplam kaç yazdýrma iþlemi gerçekleþir?   0+1+2+3+4=10
**Açýklama:** *Ýç döngü, dýþ döngünün i deðerine baðlý olarak çalýþýr. 
Her tekrarda iç döngünün çalýþma sayýsý bir artar. Toplam iþlem sayýsý n(n-1)/2 olur. 
Sabit katsayýlar ve düþük dereceli terimler göz ardý edildiðinde zaman karmaþýklýðý O(n²) þeklindedir.*

**Soru 7:**
int[] numbers = new int[n];   

for (int i = 0; i < n; i++)    
{
    numbers[i] = i * 2;    
}

**Zaman Karmaþýklýðý:** 
**Benim cevabým:**    *O(n²)*   
**Doðru cevap:**    *O(n)*
**Ek alan karmaþýklýðý:** *O(n)* 

**Soru 8:**
int total = 0;

for (int i = 0; i < numbers.Length; i++)
{
    total += numbers[i];
}

Console.WriteLine(total);

**Zaman Karmaþýklýðý:** 
**Benim cevabým:**    *O(n)*   
**Doðru cevap:**    *O(n)*
**Mevcut dizi hariç ek alan karmaþýklýðý:** *O(1)* 

**Soru 9:**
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

**Zaman Karmaþýklýðý:** 
**Benim cevabým:**    *O(n²)*   
**Doðru cevap:**    * *
**Sadeleþtirilmiþ Big O gösterimi:** *O(n²)* 