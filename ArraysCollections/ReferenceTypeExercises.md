List<int> first = new List<int>()
{
    10, 20, 30
};

List<int> second = first;

second.Add(40);
second[0] = 100;

foreach (int number in first)
{
    Console.Write(number + " ");
}


**Benim cevabım** * 100 , 20, 30, 40   second, first listesinin referansını tutuyor. 
Bu yüzden second üzerinde yapılan değişiklikler first koleksiyonunu etkiliyor*
**Doğru cevap** * 100 20 30 40*