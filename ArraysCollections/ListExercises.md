List<int> numbers = new List<int>()
{
    5, 10, 15, 20
};

numbers.Add(25);
numbers.Remove(10);
numbers.Insert(1, 50);
numbers.RemoveAt(0);

foreach (int number in numbers)
{
    Console.Write(number + " ");
}

Console.WriteLine();
Console.WriteLine(numbers.Count);

**Soru:** Listenin son hali ve ekran çıktısı nedir?
**Benim cevabım:** 
Listenin son hali:  50 , 15 , 20 , 25
Ekran çıktısı:  
50
15
20
25

4
