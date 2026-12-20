**Soru 1.** O(1) karmaþýklýðýna sahip bir algoritma mutlaka yalnýzca bir iþlem yapar.
 
**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *O(1), algoritmanýn girdi boyutu arttýkça iþlem sayýsýnýn deðiþmediðini, yani sabit kaldýðýný ifade eder. Algoritma birden fazla iþlem yapabilir. 
Önemli olan iþlem sayýsýnýn girdi boyutuna baðlý olarak artmamasýdýr.*

**Soru 2.** Big O notasyonu yalnýzca algoritmanýn en kötü durumunu ifade etmek için kullanýlabilir.

**Benim cevabým:** *Doðru*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *Big O notasyonu algoritmanýn asimptotik üst sýnýrýný ifade eder. Genellikle en kötü durum analizinde kullanýlsa da yalnýzca en kötü durumla sýnýrlý deðildir. 
Bir algoritmanýn farklý durumlarý için de üst sýnýr gösterilebilir.*

**Soru 3.** Bir dizinin eleman sayýsý oluþturulduktan sonra doðrudan deðiþtirilebilir.

**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *Array oluþturulduktan eleman sayýsý sonra doðrudan deðiþtirilemez. 
Geçici olarak bir diziye kopyalanýp boyut belirlenebilir.*

**Soru 4.** List koleksiyonunun Count ve Capacity özellikleri her zaman ayný deðerdedir.

**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *Count: Listede bulunan eleman sayýsýný gösterir. 
Capacity ise listenin bellekte ayýrdýðý mevcut kapasiteyi ifade eder.*

**Soru 5.** Dictionary içerisinde ayný anahtarla iki farklý kayýt bulunabilir.

**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *Dictionary içindeki anahtarlar unique (benzersiz) olmalýdýr*

**Soru 6.** Baðlý listenin herhangi bir elemanýna dizilerde olduðu gibi doðrudan indeksle eriþilebilir.

**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Yanlýþ*
**Açýklama:** *Referanslarla eriþilir. /  Ýstenen elemana ulaþmak için Head düðümünden baþlanarak Next referanslarý takip edilir.* 

**Soru 7.** Silinecek düðümün referansý biliniyorsa çift yönlü baðlý listede silme iþlemi O(1) olabilir.

**Benim cevabým:** *Yanlýþ*
**Doðru cevap:** *Doðru*
**Açýklama:** ** *Çift yönlü baðlý listede her düðüm önceki (Previous) ve sonraki (Next) düðümün referansýný tutar. 
Silinecek düðümün referansý biliniyorsa önceki ve sonraki düðümlerin baðlantýlarý doðrudan güncellenerek silme iþlemi O(1) zamanda gerçekleþtirilebilir. 
Ancak düðümün önce aranmasý gerekiyorsa iþlem O(n) olur.*

**NOT:** Tek yönlü baðlý listede silinecek düðümün referansý bilinse bile önceki düðümün referansý bilinmiyorsa, baðlantýyý güncellemek için önceki düðümün bulunmasý gerekir. 
Bu nedenle silme iþlemi O(n) zaman alabilir.
